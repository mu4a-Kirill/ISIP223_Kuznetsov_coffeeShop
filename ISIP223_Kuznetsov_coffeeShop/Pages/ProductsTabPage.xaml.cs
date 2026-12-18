using ISIP223_Kuznetsov_coffeeShop.Helpers;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Список товаров с поиском (администратор — полный CRUD,
    /// менеджер — только просмотр).
    /// </summary>
    public partial class ProductsTabPage : Page
    {
        /// <summary>Режим только просмотр (без кнопок редактирования).</summary>
        private readonly bool _readOnly;

        /// <param name="readOnly">true — режим просмотра (для менеджера), без добавления/редактирования/удаления</param>
        public ProductsTabPage(bool readOnly = false)
        {
            InitializeComponent();
            _readOnly = readOnly;

            if (_readOnly)
            {
                AdminButtons.Visibility = Visibility.Collapsed;
                // Убираем последнюю колонку («Редактировать»)
                DataGridProducts.Columns.RemoveAt(DataGridProducts.Columns.Count - 1);
            }

            UpdateProducts();
            this.IsVisibleChanged += (s, e) => { if ((bool)e.NewValue) UpdateProducts(); };
        }

        /// <summary>Применяет поисковую строку к списку товаров.</summary>
        private void UpdateProducts()
        {
            if (!IsInitialized) return;

            List<Products> products;
            using (var db = DbHelper.GetContext())
            {
                products = db.Products.Include(p => p.Categories).ToList();
            }

            if (!string.IsNullOrWhiteSpace(TbSearch.Text))
            {
                string query = TbSearch.Text.ToLower();
                products = products.Where(p => p.Name.ToLower().Contains(query)).ToList();
            }

            DataGridProducts.ItemsSource = products;
        }

        /// <summary>Живой поиск при вводе текста.</summary>
        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e) => UpdateProducts();

        /// <summary>Сброс поиска.</summary>
        private void BtnClear_Click(object sender, RoutedEventArgs e) => TbSearch.Text = "";

        /// <summary>Переход к созданию нового товара.</summary>
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditProductPage(null));
        }

        /// <summary>Переход к редактированию выбранного товара.</summary>
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var product = (sender as Button).DataContext as Products;
            NavigationService.Navigate(new AddEditProductPage(product));
        }

        /// <summary>Удаление товаров; товары из истории заказов удалять нельзя.</summary>
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var productsToDelete = DataGridProducts.SelectedItems.Cast<Products>().ToList();
            if (productsToDelete.Count == 0)
            {
                MessageHelper.Warning("Выберите товары для удаления!");
                return;
            }

            if (MessageHelper.Confirm($"Удалить {productsToDelete.Count} товаров?\nСвязанные поставки также будут удалены!"))
            {
                using (var db = DbHelper.GetContext())
                {
                    // Товар, зафиксированный в истории заказов, удалять нельзя —
                    // FK_OrderItems_Products создан без каскадного удаления
                    var usedIds = db.OrderItems.Select(i => i.ProductId).Distinct().ToList();
                    var blocked = productsToDelete.Where(p => usedIds.Contains(p.ProductId)).ToList();
                    if (blocked.Count > 0)
                    {
                        MessageHelper.Warning("Нельзя удалить товары, которые есть в заказах:\n" +
                            string.Join(", ", blocked.Select(p => p.Name)) +
                            "\nОни хранятся в истории продаж.");
                        return;
                    }

                    foreach (var p in productsToDelete)
                    {
                        var productInDb = db.Products.Find(p.ProductId);
                        if (productInDb != null) db.Products.Remove(productInDb);
                    }
                    db.SaveChanges();
                }
                UpdateProducts();
            }
        }
    }
}
