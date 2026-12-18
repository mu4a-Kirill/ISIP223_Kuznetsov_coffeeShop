using ISIP223_Kuznetsov_coffeeShop.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Витрина меню с фото, поиском, фильтром по категории и наличию,
    /// сортировкой по цене. Используется в двух режимах:
    /// сотрудник (роль User) – оформление заказов, свои заказы, личный кабинет;
    /// гость (user == null) – только просмотр каталога без авторизации.
    /// </summary>
    public partial class UserPage : Page
    {
        /// <summary>Текущий авторизованный пользователь; null – гостевой режим.</summary>
        private Users _currentUser;

        public UserPage(Users user = null)
        {
            InitializeComponent();
            _currentUser = user;

            if (_currentUser == null)
            {
                // Гость: только каталог, без заказов и личного кабинета
                Title = "Каталог (гостевой режим)";
                BtnMyOrders.Visibility = Visibility.Collapsed;
                BtnProfile.Visibility = Visibility.Collapsed;
                BtnToAuth.Visibility = Visibility.Visible;
            }

            LoadCategories();
            UpdateProducts();
        }

        /// <summary>В гостевом режиме скрывает кнопку «Заказать» у каждой карточки товара.</summary>
        private void BtnOrder_Loaded(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null)
            {
                (sender as Button).Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>Возврат гостя на страницу авторизации.</summary>
        private void BtnToAuth_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }

        /// <summary>Заполняет фильтр категорий (пункт «Все категории» — без фильтра).</summary>
        private void LoadCategories()
        {
            using (var db = new DB_Kuznetsov_coffeeShopEntities())
            {
                var categories = db.Categories.ToList();
                categories.Insert(0, new Categories { CategoryId = 0, Name = "Все категории" });
                CmbCategory.ItemsSource = categories;
                CmbCategory.SelectedIndex = 0;
            }
        }

        /// <summary>Применяет поиск, фильтры и сортировку к витрине товаров.</summary>
        private void UpdateProducts()
        {
            if (!IsInitialized) return;

            List<Products> allProducts;
            using (var db = new DB_Kuznetsov_coffeeShopEntities())
            {
                allProducts = db.Products.Include(p => p.Categories).ToList();
            }

            if (!string.IsNullOrWhiteSpace(TbSearch.Text))
            {
                allProducts = allProducts.Where(p => p.Name.ToLower().Contains(TbSearch.Text.ToLower())).ToList();
            }

            if (CbInStock.IsChecked == true)
            {
                allProducts = allProducts.Where(p => p.StockQuantity > 0).ToList();
            }

            var selectedCategory = CmbCategory.SelectedItem as Categories;
            if (selectedCategory != null && selectedCategory.CategoryId > 0)
            {
                allProducts = allProducts.Where(p => p.CategoryId == selectedCategory.CategoryId).ToList();
            }

            if (CmbSort.SelectedIndex == 0) 
            {
                allProducts = allProducts.OrderBy(p => p.Cost).ToList();
            }
            else 
            {
                allProducts = allProducts.OrderByDescending(p => p.Cost).ToList();
            }

            ListProducts.ItemsSource = allProducts;
        }
        /// <summary>Переход к списку собственных заказов баристы.</summary>
        private void BtnMyOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MyOrdersPage(_currentUser));
        }

        /// <summary>Переход в личный кабинет.</summary>
        private void BtnProfile_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProfilePage(_currentUser));
        }

        /// <summary>Оформление заказа сотрудником: корзина позиций, проверка и списание остатков.</summary>
        private void BtnOrder_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null)
            {
                MessageBox.Show("Для оформления заказа необходимо войти в аккаунт.", "Гостевой режим",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var product = (sender as Button).DataContext as Products;
            if (product == null) return;

            if (product.StockQuantity <= 0)
            {
                MessageBox.Show($"Товар «{product.Name}» закончился на складе!", "Нет в наличии",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new OrderDialog(product, _currentUser)
            {
                Owner = Window.GetWindow(this)
            };

            if (dialog.ShowDialog() == true)
            {
                MessageBox.Show("Заказ оформлен со статусом «Новый»!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                UpdateProducts(); // обновить остатки на витрине
            }
        }
        /// <summary>Живой поиск по названию товара.</summary>
        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e) => UpdateProducts();
        /// <summary>Сортировка витрины по цене.</summary>
        private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateProducts();
        /// <summary>Фильтрация витрины по категории.</summary>
        private void CmbCategory_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateProducts();
        /// <summary>Фильтр «только в наличии» (включение).</summary>
        private void CbInStock_Checked(object sender, RoutedEventArgs e) => UpdateProducts();
        /// <summary>Фильтр «только в наличии» (выключение).</summary>
        private void CbInStock_Unchecked(object sender, RoutedEventArgs e) => UpdateProducts();

        /// <summary>Сброс всех фильтров витрины.</summary>
        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            TbSearch.Text = "";
            CmbCategory.SelectedIndex = 0;
            CmbSort.SelectedIndex = 0;
            CbInStock.IsChecked = false;
        }

    }
}