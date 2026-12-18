using ISIP223_Kuznetsov_coffeeShop.Helpers;
using System.Windows;
using System.Windows.Controls;

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Рабочее место менеджера (роль Manager).
    /// Менеджер управляет заказами и поставками,
    /// товары и сотрудники доступны только на просмотр.
    /// </summary>
    public partial class ManagerPage : Page
    {
        private readonly Users _currentUser;

        public ManagerPage(Users user)
        {
            InitializeComponent();
            _currentUser = user;
            TbGreeting.Text = $"Добро пожаловать, {user.FullName}!";
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new OrdersTabPage(readOnly: true));
        private void BtnSupplies_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new SuppliesTabPage());
        private void BtnProducts_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new ProductsTabPage(readOnly: true));
        private void BtnEmployees_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new EmployeesTabPage(readOnly: true));

        private void BtnProfile_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new ProfilePage(_currentUser));
    }
}
