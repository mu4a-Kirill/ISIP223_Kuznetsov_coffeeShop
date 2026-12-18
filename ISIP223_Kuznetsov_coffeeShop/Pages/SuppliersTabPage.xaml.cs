using ISIP223_Kuznetsov_coffeeShop.Helpers;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Список поставщиков с поиском по названию (администратор).
    /// </summary>
    public partial class SuppliersTabPage : Page
    {
        public SuppliersTabPage()
        {
            InitializeComponent();
            UpdateSuppliers();
            this.IsVisibleChanged += (s, e) => { if ((bool)e.NewValue) UpdateSuppliers(); };
        }

        /// <summary>Применяет поисковую строку к списку поставщиков.</summary>
        private void UpdateSuppliers()
        {
            if (!IsInitialized) return;

            List<Suppliers> suppliers;
            using (var db = DbHelper.GetContext())
            {
                suppliers = db.Suppliers.ToList();
            }

            if (!string.IsNullOrWhiteSpace(TbSearch.Text))
            {
                string query = TbSearch.Text.ToLower();
                suppliers = suppliers.Where(s => s.Name.ToLower().Contains(query)).ToList();
            }

            DataGridSuppliers.ItemsSource = suppliers;
        }

        /// <summary>Живой поиск при вводе текста.</summary>
        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e) => UpdateSuppliers();

        /// <summary>Сброс поиска.</summary>
        private void BtnClear_Click(object sender, RoutedEventArgs e) => TbSearch.Text = "";

        /// <summary>Переход к созданию нового поставщика.</summary>
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditSupplierPage(null));
        }

        /// <summary>Переход к редактированию выбранного поставщика.</summary>
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var supplier = (sender as Button).DataContext as Suppliers;
            NavigationService.Navigate(new AddEditSupplierPage(supplier));
        }

        /// <summary>Удаление выбранных поставщиков с подтверждением (каскадно удаляет поставки).</summary>
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var toDelete = DataGridSuppliers.SelectedItems.Cast<Suppliers>().ToList();
            if (toDelete.Count == 0)
            {
                MessageHelper.Warning("Выберите поставщиков для удаления!");
                return;
            }

            if (MessageHelper.Confirm($"Удалить {toDelete.Count} поставщиков?\nВсе связанные поставки также будут удалены!"))
            {
                try
                {
                    using (var db = DbHelper.GetContext())
                    {
                        foreach (var s in toDelete)
                        {
                            var inDb = db.Suppliers.Find(s.SupplierId);
                            if (inDb != null) db.Suppliers.Remove(inDb);
                        }
                        db.SaveChanges();
                    }
                    UpdateSuppliers();
                }
                catch (System.Exception ex)
                {
                    MessageHelper.Error("Ошибка при удалении: " + ex.Message);
                }
            }
        }
    }
}
