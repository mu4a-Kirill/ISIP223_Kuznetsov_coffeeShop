using ISIP223_Kuznetsov_coffeeShop.Helpers;
using System.Windows;
using System.Windows.Controls;

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Панель администратора: переходы ко всем разделам системы
    /// (пользователи, товары, заказы, кофейни, сотрудники,
    /// поставщики, поставки, справочники, отчёты, личный кабинет).
    /// </summary>
    public partial class AdminPage : Page
    {
        /// <summary>Текущий авторизованный администратор.</summary>
        private readonly Users _currentAdmin;

        public AdminPage(Users admin)
        {
            InitializeComponent();
            _currentAdmin = admin;
        }

        private void BtnUsers_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new UsersTabPage(_currentAdmin));
        private void BtnProducts_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new ProductsTabPage());
        private void BtnOrders_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new OrdersTabPage());
        private void BtnCafes_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new CafesTabPage());
        private void BtnEmployees_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new EmployeesTabPage());
        private void BtnSuppliers_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new SuppliersTabPage());
        private void BtnSupplies_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new SuppliesTabPage());
        private void BtnReferences_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new ReferencesPage());
        private void BtnCharts_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new DiagrammPage());
        private void BtnProfile_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new ProfilePage(_currentAdmin));
    }
}
