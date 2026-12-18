using ISIP223_Kuznetsov_coffeeShop.Helpers;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Список сотрудников: поиск по ФИО, фильтрация по кофейне,
    /// сортировка по зарплате. Для менеджера — режим только просмотр.
    /// </summary>
    public partial class EmployeesTabPage : Page
    {
        /// <summary>Режим только просмотр (без кнопок редактирования).</summary>
        private readonly bool _readOnly;

        /// <param name="readOnly">true — режим просмотра (для менеджера)</param>
        public EmployeesTabPage(bool readOnly = false)
        {
            InitializeComponent();
            _readOnly = readOnly;

            if (_readOnly)
            {
                AdminButtons.Visibility = Visibility.Collapsed;
                // Убираем последнюю колонку («Редактировать»)
                DataGridEmployees.Columns.RemoveAt(DataGridEmployees.Columns.Count - 1);
            }

            LoadCafes();
            UpdateEmployees();
            this.IsVisibleChanged += (s, e) => { if ((bool)e.NewValue) UpdateEmployees(); };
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

        /// <summary>Применяет поиск, фильтр и сортировку к списку сотрудников.</summary>
        private void UpdateEmployees()
        {
            if (!IsInitialized) return;

            List<Employees> employees;
            using (var db = DbHelper.GetContext())
            {
                employees = db.Employees
                    .Include(emp => emp.Positions)
                    .Include(emp => emp.Cafes)
                    .ToList();
            }

            // Поиск по ФИО
            if (!string.IsNullOrWhiteSpace(TbSearch.Text))
            {
                string query = TbSearch.Text.ToLower();
                employees = employees.Where(emp => emp.FullName.ToLower().Contains(query)).ToList();
            }

            // Фильтрация по кофейне
            var selectedCafe = CmbCafeFilter.SelectedItem as Cafes;
            if (selectedCafe != null && selectedCafe.CafeId > 0)
            {
                employees = employees.Where(emp => emp.CafeId == selectedCafe.CafeId).ToList();
            }

            // Сортировка по зарплате
            employees = CmbSort.SelectedIndex == 0
                ? employees.OrderByDescending(emp => emp.Salary).ToList()
                : employees.OrderBy(emp => emp.Salary).ToList();

            DataGridEmployees.ItemsSource = employees;
        }

        /// <summary>Единый обработчик изменения любого фильтра.</summary>
        private void Filter_Changed(object sender, RoutedEventArgs e) => UpdateEmployees();

        /// <summary>Сброс всех фильтров.</summary>
        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            TbSearch.Text = "";
            CmbCafeFilter.SelectedIndex = 0;
            CmbSort.SelectedIndex = 0;
        }

        /// <summary>Переход к созданию нового сотрудника.</summary>
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditEmployeePage(null));
        }

        /// <summary>Переход к редактированию выбранного сотрудника.</summary>
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var employee = (sender as Button).DataContext as Employees;
            NavigationService.Navigate(new AddEditEmployeePage(employee));
        }

        /// <summary>Удаление выбранных сотрудников с подтверждением.</summary>
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var toDelete = DataGridEmployees.SelectedItems.Cast<Employees>().ToList();
            if (toDelete.Count == 0)
            {
                MessageHelper.Warning("Выберите сотрудников для удаления!");
                return;
            }

            if (MessageHelper.Confirm($"Удалить {toDelete.Count} сотрудников?"))
            {
                try
                {
                    using (var db = DbHelper.GetContext())
                    {
                        foreach (var emp in toDelete)
                        {
                            var inDb = db.Employees.Find(emp.EmployeeId);
                            if (inDb != null) db.Employees.Remove(inDb);
                        }
                        db.SaveChanges();
                    }
                    UpdateEmployees();
                }
                catch (System.Exception ex)
                {
                    MessageHelper.Error("Ошибка при удалении: " + ex.Message);
                }
            }
        }
    }
}
