using ISIP223_Kuznetsov_coffeeShop.Helpers;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Список поставок: поиск по товару/поставщику, фильтр по кофейне,
    /// сортировка по дате. Доступен администратору и менеджеру.
    /// </summary>
    public partial class SuppliesTabPage : Page
    {
        public SuppliesTabPage()
        {
            InitializeComponent();
            LoadCafes();
            UpdateSupplies();
            this.IsVisibleChanged += (s, e) => { if ((bool)e.NewValue) UpdateSupplies(); };
        }

        /// <summary>Заполняет фильтр кофеен (пункт «Все кофейни» — без фильтра).</summary>
        private void LoadCafes()
        {
            using (var db = DbHelper.GetContext())
            {
                var cafes = db.Cafes.ToList();
                cafes.Insert(0, new Cafes { CafeId = 0, Name = "Все кофейни" });
                CmbCafeFilter.ItemsSource = cafes;
                CmbCafeFilter.SelectedIndex = 0;
            }
        }

        /// <summary>Применяет поиск, фильтр и сортировку к списку поставок.</summary>
        private void UpdateSupplies()
        {
            if (!IsInitialized) return;

            List<Supplies> supplies;
            using (var db = DbHelper.GetContext())
            {
                supplies = db.Supplies
                    .Include(s => s.Suppliers)
                    .Include(s => s.Cafes)
                    .Include(s => s.Products)
                    .ToList();
            }

            // Поиск по товару или поставщику
            if (!string.IsNullOrWhiteSpace(TbSearch.Text))
            {
                string query = TbSearch.Text.ToLower();
                supplies = supplies.Where(s => s.Products.Name.ToLower().Contains(query)
                                            || s.Suppliers.Name.ToLower().Contains(query)).ToList();
            }

            // Фильтрация по кофейне
            var selectedCafe = CmbCafeFilter.SelectedItem as Cafes;
            if (selectedCafe != null && selectedCafe.CafeId > 0)
            {
                supplies = supplies.Where(s => s.CafeId == selectedCafe.CafeId).ToList();
            }

            // Сортировка по дате
            supplies = CmbSort.SelectedIndex == 0
                ? supplies.OrderByDescending(s => s.SupplyDate).ToList()
                : supplies.OrderBy(s => s.SupplyDate).ToList();

            DataGridSupplies.ItemsSource = supplies;
        }

        /// <summary>Единый обработчик изменения любого фильтра.</summary>
        private void Filter_Changed(object sender, RoutedEventArgs e) => UpdateSupplies();

        /// <summary>Сброс всех фильтров.</summary>
        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            TbSearch.Text = "";
            CmbCafeFilter.SelectedIndex = 0;
            CmbSort.SelectedIndex = 0;
        }

        /// <summary>Переход к созданию новой поставки.</summary>
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditSupplyPage(null));
        }

        /// <summary>Переход к редактированию выбранной поставки.</summary>
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var supply = (sender as Button).DataContext as Supplies;
            NavigationService.Navigate(new AddEditSupplyPage(supply));
        }

        /// <summary>Удаление выбранных поставок с подтверждением.</summary>
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var toDelete = DataGridSupplies.SelectedItems.Cast<Supplies>().ToList();
            if (toDelete.Count == 0)
            {
                MessageHelper.Warning("Выберите поставки для удаления!");
                return;
            }

            if (MessageHelper.Confirm($"Удалить {toDelete.Count} поставок?"))
            {
                try
                {
                    using (var db = DbHelper.GetContext())
                    {
                        foreach (var s in toDelete)
                        {
                            var inDb = db.Supplies.Find(s.SupplyId);
                            if (inDb != null) db.Supplies.Remove(inDb);
                        }
                        db.SaveChanges();
                    }
                    UpdateSupplies();
                }
                catch (System.Exception ex)
                {
                    MessageHelper.Error("Ошибка при удалении: " + ex.Message);
                }
            }
        }
    }
}
