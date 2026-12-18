using ISIP223_Kuznetsov_coffeeShop.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Диалог оформления заказа баристой (роль User).
    /// Заказ — корзина из нескольких позиций (OrderItems).
    /// Создает заказ со статусом «Новый» и списывает остаток каждого товара.
    /// </summary>
    public partial class OrderDialog : Window
    {
        private readonly Users _currentUser;
        private readonly List<OrderItems> _cart = new List<OrderItems>();

        public OrderDialog(Products product, Users user)
        {
            _currentUser = user;
            InitializeComponent();

            using (var db = DbHelper.GetContext())
            {
                CmbCafe.ItemsSource = db.Cafes.ToList();
                CmbCafe.SelectedIndex = 0;
                CmbProduct.ItemsSource = db.Products.ToList();
            }

            // Товар, с карточки которого открыли диалог, сразу попадает в корзину
            if (product != null)
            {
                _cart.Add(new OrderItems
                {
                    ProductId = product.ProductId,
                    Products = product,
                    Quantity = 1,
                    Price = product.Cost
                });
                CmbProduct.SelectedItem = CmbProduct.Items.Cast<Products>()
                    .FirstOrDefault(p => p.ProductId == product.ProductId);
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

            // Одинаковый товар не дублируем — увеличиваем количество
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

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (CmbCafe.SelectedValue == null)
            {
                MessageHelper.Warning("Выберите кофейню!");
                return;
            }

            if (_cart.Count == 0)
            {
                MessageHelper.Warning("Добавьте хотя бы один товар в заказ!");
                return;
            }

            using (var db = DbHelper.GetContext())
            {
                // Сначала проверяем остатки по всем позициям сразу,
                // чтобы не создавать заказ частично
                foreach (var item in _cart)
                {
                    var productInDb = db.Products.Find(item.ProductId);
                    if (productInDb == null || productInDb.StockQuantity < item.Quantity)
                    {
                        MessageHelper.Warning($"Недостаточно товара «{item.Products?.Name}»!\n" +
                                              $"В наличии: {productInDb?.StockQuantity ?? 0} шт., требуется: {item.Quantity} шт.");
                        return;
                    }
                }

                // Статус «Новый» — первый в справочнике
                var newStatus = db.OrderStatuses
                    .FirstOrDefault(s => s.StatusName == "Новый")
                    ?? db.OrderStatuses.First();

                var order = new Orders
                {
                    CafeId = (int)CmbCafe.SelectedValue,
                    UserId = _currentUser.UserId,
                    OrderDate = DateTime.Now,
                    StatusId = newStatus.StatusId
                };

                foreach (var item in _cart)
                {
                    var productInDb = db.Products.Find(item.ProductId);
                    productInDb.StockQuantity -= item.Quantity;

                    // Цену фиксируем актуальной на момент оформления
                    order.OrderItems.Add(new OrderItems
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = productInDb.Cost
                    });
                }

                db.Orders.Add(order);
                db.SaveChanges();
            }

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
