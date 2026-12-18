using ISIP223_Kuznetsov_coffeeShop.Helpers;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Заказы текущего баристы.
    /// Бариста сам двигает заказ по цепочке:
    /// «Новый» -> «В работе» -> «Завершен» (или «Отменен»).
    /// Закрытые заказы изменять нельзя.
    /// </summary>
    public partial class MyOrdersPage : Page
    {
        private readonly Users _currentUser;

        public MyOrdersPage(Users user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadOrders();
        }

        private void LoadOrders()
        {
            using (var db = DbHelper.GetContext())
            {
                DataGridOrders.ItemsSource = db.Orders
                    .Include(o => o.Cafes)
                    .Include(o => o.OrderStatuses)
                    .Include(o => o.OrderItems.Select(i => i.Products))
                    .Where(o => o.UserId == _currentUser.UserId)
                    .OrderByDescending(o => o.OrderDate)
                    .ToList();
            }
            UpdateButtons();
        }

        private Orders SelectedOrder => DataGridOrders.SelectedItem as Orders;

        private string SelectedStatus => SelectedOrder?.OrderStatuses?.StatusName;

        /// <summary>Кнопки доступны только для осмысленных переходов статусов.</summary>
        private void UpdateButtons()
        {
            bool isNew = SelectedStatus == "Новый";
            bool inWork = SelectedStatus == "В работе";

            BtnStartWork.IsEnabled = isNew;
            BtnComplete.IsEnabled = isNew || inWork;
            BtnCancel.IsEnabled = isNew || inWork;
        }

        private void DataGridOrders_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateButtons();

        /// <summary>Смена статуса заказа с проверками и возвратом товара при отмене.</summary>
        private void ChangeStatus(string newStatusName)
        {
            var order = SelectedOrder;
            if (order == null) return;

            using (var db = DbHelper.GetContext())
            {
                var orderInDb = db.Orders.Find(order.OrderId);
                var newStatus = db.OrderStatuses.FirstOrDefault(s => s.StatusName == newStatusName);
                if (orderInDb == null || newStatus == null) return;

                orderInDb.StatusId = newStatus.StatusId;

                // При отмене заказа все позиции возвращаются на склад
                if (newStatusName == "Отменен")
                {
                    db.Entry(orderInDb).Collection(o => o.OrderItems).Load();
                    foreach (var item in orderInDb.OrderItems)
                    {
                        var product = db.Products.Find(item.ProductId);
                        if (product != null) product.StockQuantity += item.Quantity;
                    }
                }

                db.SaveChanges();
            }

            LoadOrders();
        }

        private void BtnStartWork_Click(object sender, RoutedEventArgs e)
        {
            ChangeStatus("В работе");
        }

        private void BtnComplete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageHelper.Confirm("Заказ выдан гостю? Завершенный заказ изменить нельзя."))
            {
                ChangeStatus("Завершен");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (MessageHelper.Confirm("Отменить заказ? Товар вернется на склад."))
            {
                ChangeStatus("Отменен");
            }
        }
    }
}
