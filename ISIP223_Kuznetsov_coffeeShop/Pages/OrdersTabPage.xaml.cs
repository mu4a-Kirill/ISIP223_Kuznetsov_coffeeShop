using ISIP223_Kuznetsov_coffeeShop.Helpers;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Список всех заказов сети: поиск по составу/сотруднику,
    /// фильтр по статусу, сортировка по дате.
    /// Администратор — полный CRUD, менеджер — только просмотр.
    /// Закрытые (завершённые/отменённые) заказы изменять нельзя.
    /// </summary>
    public partial class OrdersTabPage : Page
    {
        /// <summary>Режим только просмотр (без кнопок редактирования).</summary>
        private readonly bool _readOnly;

        /// <param name="readOnly">true — режим просмотра (для менеджера)</param>
        public OrdersTabPage(bool readOnly = false)
        {
            InitializeComponent();
            _readOnly = readOnly;

            if (_readOnly)
            {
                AdminButtons.Visibility = Visibility.Collapsed;
                // Убираем последнюю колонку («Редактировать»)
                DataGridOrders.Columns.RemoveAt(DataGridOrders.Columns.Count - 1);
            }

            LoadStatuses();
            UpdateOrders();
            this.IsVisibleChanged += (s, e) => { if ((bool)e.NewValue) UpdateOrders(); };
        }

        /// <summary>Заполняет фильтр статусов (пункт «Все статусы» — без фильтра).</summary>
        private void LoadStatuses()
        {
            using (var db = DbHelper.GetContext())
            {
                var statuses = db.OrderStatuses.ToList();
                statuses.Insert(0, new OrderStatuses { StatusId = 0, StatusName = "Все статусы" });
                CmbStatusFilter.ItemsSource = statuses;
                CmbStatusFilter.SelectedIndex = 0;
            }
        }

        /// <summary>Применяет поиск, фильтр и сортировку к списку заказов.</summary>
        private void UpdateOrders()
        {
            if (!IsInitialized) return;

            List<Orders> orders;
            using (var db = DbHelper.GetContext())
            {
                orders = db.Orders
                    .Include(o => o.Cafes)
                    .Include(o => o.Users)
                    .Include(o => o.OrderStatuses)
                    .Include(o => o.OrderItems.Select(i => i.Products))
                    .ToList();
            }

            // Поиск по составу заказа или ФИО сотрудника
            if (!string.IsNullOrWhiteSpace(TbSearch.Text))
            {
                string query = TbSearch.Text.ToLower();
                orders = orders.Where(o => o.ItemsText.ToLower().Contains(query)
                                        || o.Users.FullName.ToLower().Contains(query)).ToList();
            }

            // Фильтрация по статусу
            var selectedStatus = CmbStatusFilter.SelectedItem as OrderStatuses;
            if (selectedStatus != null && selectedStatus.StatusId > 0)
            {
                orders = orders.Where(o => o.StatusId == selectedStatus.StatusId).ToList();
            }

            // Сортировка по дате
            orders = CmbSort.SelectedIndex == 0
                ? orders.OrderByDescending(o => o.OrderDate).ToList()
                : orders.OrderBy(o => o.OrderDate).ToList();

            DataGridOrders.ItemsSource = orders;
        }

        /// <summary>Единый обработчик изменения любого фильтра.</summary>
        private void Filter_Changed(object sender, RoutedEventArgs e) => UpdateOrders();

        /// <summary>Сброс всех фильтров.</summary>
        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            TbSearch.Text = "";
            CmbStatusFilter.SelectedIndex = 0;
            CmbSort.SelectedIndex = 0;
        }

        /// <summary>Переход к созданию нового заказа.</summary>
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditOrderPage(null));
        }

        /// <summary>Закрытые (завершенные и отмененные) заказы изменять нельзя.</summary>
        private static bool IsClosed(Orders order)
        {
            string status = order.OrderStatuses?.StatusName;
            return status == "Завершен" || status == "Отменен";
        }

        /// <summary>Переход к редактированию заказа; закрытые заказы заблокированы.</summary>
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var order = (sender as Button).DataContext as Orders;
            if (IsClosed(order))
            {
                MessageHelper.Warning($"Заказ №{order.OrderId} уже закрыт (статус «{order.OrderStatuses.StatusName}»).\nРедактировать закрытые заказы нельзя.");
                return;
            }
            NavigationService.Navigate(new AddEditOrderPage(order));
        }

        /// <summary>Удаление заказов; закрытые заказы — история продаж, удалять нельзя.</summary>
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var ordersToDelete = DataGridOrders.SelectedItems.Cast<Orders>().ToList();
            if (ordersToDelete.Count == 0)
            {
                MessageHelper.Warning("Выберите заказы для удаления!");
                return;
            }

            if (ordersToDelete.Any(IsClosed))
            {
                MessageHelper.Warning("В выборке есть закрытые (завершенные/отмененные) заказы.\nИх удалять нельзя — это история продаж.");
                return;
            }

            if (MessageHelper.Confirm($"Удалить {ordersToDelete.Count} заказов?"))
            {
                using (var db = DbHelper.GetContext())
                {
                    foreach (var o in ordersToDelete)
                    {
                        var orderInDb = db.Orders.Find(o.OrderId);
                        if (orderInDb != null) db.Orders.Remove(orderInDb);
                    }
                    db.SaveChanges();
                }
                UpdateOrders();
            }
        }
    }
}
