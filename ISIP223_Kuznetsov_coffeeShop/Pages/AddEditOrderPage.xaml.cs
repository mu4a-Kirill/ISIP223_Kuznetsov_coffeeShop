using ISIP223_Kuznetsov_coffeeShop.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Создание/редактирование заказа администратором (от имени баристы).
    /// Заказ состоит из шапки (кофейня, сотрудник, дата, статус)
    /// и списка позиций (OrderItems) с количеством и ценой на момент заказа.
    /// Логика склада:
    ///  - создание активного заказа списывает остаток каждого товара;
    ///  - при редактировании старое списание откатывается целиком
    ///    и применяется новое по всем позициям;
    ///  - отменённый заказ остаток не трогает.
    /// Закрытые (завершённые/отменённые) заказы сюда не попадают —
    /// это блокируется на странице списка заказов.
    /// </summary>
    public partial class AddEditOrderPage : Page
    {
        private readonly Orders _currentOrder;
        private readonly List<OrderItems> _cart = new List<OrderItems>();

        public AddEditOrderPage(Orders order)
        {
            InitializeComponent();

            using (var db = DbHelper.GetContext())
            {
                CmbCafe.ItemsSource = db.Cafes.ToList();
                // Заказ оформляется за баристу (роль User);
                // автор текущего заказа добавляется в список в любом случае
                int currentUserId = order?.UserId ?? 0;
                CmbUser.ItemsSource = db.Users
                    .Where(u => u.UserRoles.RoleName == "User" || u.UserId == currentUserId)
                    .ToList();
                CmbProduct.ItemsSource = db.Products.ToList();
                CmbStatus.ItemsSource = db.OrderStatuses.ToList();
            }

            if (order != null)
            {
                _currentOrder = order;
                TbTitle.Text = "Редактирование заказа";

                CmbCafe.SelectedValue = order.CafeId;
                CmbUser.SelectedValue = order.UserId;
                DpOrderDate.SelectedDate = order.OrderDate;
                CmbStatus.SelectedValue = order.StatusId;

                // Копируем позиции заказа в редактируемую корзину
                // (заказ пришёл со страницы списка с загруженными OrderItems)
                if (order.OrderItems != null)
                {
                    foreach (var item in order.OrderItems)
                    {
                        _cart.Add(new OrderItems
                        {
                            ProductId = item.ProductId,
                            Products = item.Products,
                            Quantity = item.Quantity,
                            Price = item.Price
                        });
                    }
                }
            }
            else
            {
                _currentOrder = new Orders();
                TbTitle.Text = "Новый заказ";
                DpOrderDate.SelectedDate = DateTime.Now;
                // По умолчанию — статус «Новый»
                var statuses = CmbStatus.Items.Cast<OrderStatuses>().ToList();
                var newStatus = statuses.FirstOrDefault(s => s.StatusName == "Новый") ?? statuses.FirstOrDefault();
                if (newStatus != null) CmbStatus.SelectedValue = newStatus.StatusId;
            }

            RefreshCart();
        }

        /// <summary>Перерисовка корзины и итоговой суммы.</summary>
        private void RefreshCart()
        {
            LbCart.ItemsSource = null;
            LbCart.ItemsSource = _cart;
            TbTotal.Text = $"Итого: {_cart.Sum(i => i.Price * i.Quantity):N2} руб.";
        }

        private void BtnAddItem_Click(object sender, RoutedEventArgs e)
        {
            var product = CmbProduct.SelectedItem as Products;
            if (product == null)
            {
                MessageHelper.Warning("Выберите товар!");
                return;
            }

            if (!int.TryParse(TbQuantity.Text, out int qty) || qty <= 0)
            {
                MessageHelper.Warning("Введите корректное количество (целое число больше 0)!");
                return;
            }

            var existing = _cart.FirstOrDefault(i => i.ProductId == product.ProductId);
            if (existing != null)
            {
                existing.Quantity += qty;
            }
            else
            {
                _cart.Add(new OrderItems
                {
                    ProductId = product.ProductId,
                    Products = product,
                    Quantity = qty,
                    Price = product.Cost
                });
            }
            RefreshCart();
        }

        private void BtnRemoveItem_Click(object sender, RoutedEventArgs e)
        {
            var item = LbCart.SelectedItem as OrderItems;
            if (item == null)
            {
                MessageHelper.Warning("Выберите позицию в списке!");
                return;
            }
            _cart.Remove(item);
            RefreshCart();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CmbCafe.SelectedItem == null || CmbUser.SelectedItem == null || CmbStatus.SelectedItem == null)
            {
                MessageHelper.Warning("Выберите кофейню, сотрудника и статус!");
                return;
            }

            if (_cart.Count == 0)
            {
                MessageHelper.Warning("Добавьте хотя бы один товар в заказ!");
                return;
            }

            if (DpOrderDate.SelectedDate == null)
            {
                MessageHelper.Warning("Выберите дату заказа!");
                return;
            }

            if (DpOrderDate.SelectedDate.Value > DateTime.Now)
            {
                MessageHelper.Warning("Дата заказа не может быть в будущем!");
                return;
            }

            using (var db = DbHelper.GetContext())
            {
                int newStatusId = (int)CmbStatus.SelectedValue;
                string newStatusName = db.OrderStatuses.Find(newStatusId)?.StatusName;
                bool newIsActive = newStatusName != "Отменен";

                if (_currentOrder.OrderId == 0)
                {
                    // === Новый заказ ===
                    if (newIsActive && !TryDeductStock(db, out string error))
                    {
                        MessageHelper.Warning(error);
                        return;
                    }

                    var order = new Orders
                    {
                        CafeId = (int)CmbCafe.SelectedValue,
                        UserId = (int)CmbUser.SelectedValue,
                        OrderDate = DpOrderDate.SelectedDate.Value,
                        StatusId = newStatusId
                    };

                    foreach (var item in _cart)
                    {
                        order.OrderItems.Add(new OrderItems
                        {
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            Price = db.Products.Find(item.ProductId).Cost
                        });
                    }

                    db.Orders.Add(order);
                }
                else
                {
                    // === Редактирование: откатываем старое списание, применяем новое ===
                    var orderInDb = db.Orders
                        .Include(o => o.OrderItems)
                        .FirstOrDefault(o => o.OrderId == _currentOrder.OrderId);
                    if (orderInDb == null) return;

                    string oldStatusName = db.OrderStatuses.Find(orderInDb.StatusId)?.StatusName;
                    bool oldWasActive = oldStatusName != "Отменен";

                    // 1. Вернуть старое списание на склад
                    if (oldWasActive)
                    {
                        foreach (var oldItem in orderInDb.OrderItems)
                        {
                            var oldProduct = db.Products.Find(oldItem.ProductId);
                            if (oldProduct != null) oldProduct.StockQuantity += oldItem.Quantity;
                        }
                    }

                    // 2. Списать по новому составу
                    //    (если не хватит товара — выходим без SaveChanges,
                    //     контекст выбрасывается и остатки в БД не портятся)
                    if (newIsActive && !TryDeductStock(db, out string error))
                    {
                        MessageHelper.Warning(error);
                        return;
                    }

                    // 3. Заменить позиции заказа
                    db.OrderItems.RemoveRange(orderInDb.OrderItems.ToList());
                    foreach (var item in _cart)
                    {
                        db.OrderItems.Add(new OrderItems
                        {
                            OrderId = orderInDb.OrderId,
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            Price = db.Products.Find(item.ProductId).Cost
                        });
                    }

                    // 4. Обновить шапку заказа
                    orderInDb.CafeId = (int)CmbCafe.SelectedValue;
                    orderInDb.UserId = (int)CmbUser.SelectedValue;
                    orderInDb.OrderDate = DpOrderDate.SelectedDate.Value;
                    orderInDb.StatusId = newStatusId;
                }

                try
                {
                    db.SaveChanges();
                    MessageHelper.Info("Заказ сохранен!");
                    NavigationService.GoBack();
                }
                catch (Exception ex)
                {
                    MessageHelper.Error("Ошибка: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Проверяет остатки по всей корзине и списывает их.
        /// При нехватке любого товара возвращает false и не меняет контекст.
        /// </summary>
        private bool TryDeductStock(DB_Kuznetsov_coffeeShopEntities db, out string error)
        {
            foreach (var item in _cart)
            {
                var product = db.Products.Find(item.ProductId);
                if (product == null || product.StockQuantity < item.Quantity)
                {
                    error = $"Недостаточно товара «{item.Products?.Name}»!\n" +
                            $"В наличии: {product?.StockQuantity ?? 0} шт., требуется: {item.Quantity} шт.";
                    return false;
                }
            }

            foreach (var item in _cart)
            {
                db.Products.Find(item.ProductId).StockQuantity -= item.Quantity;
            }

            error = null;
            return true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();
    }
}
