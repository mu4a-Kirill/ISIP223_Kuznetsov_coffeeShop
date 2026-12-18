using ISIP223_Kuznetsov_coffeeShop.Helpers;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Список пользователей системы (администратор).
    /// Защиты: нельзя удалить собственную учётную запись,
    /// редактировать/удалять чужих администраторов.
    /// </summary>
    public partial class UsersTabPage : Page
    {
        /// <summary>Администратор, работающий со списком.</summary>
        private readonly Users _currentAdmin;

        /// <summary>Загружает список пользователей с ролями.</summary>
        /// <param name="currentAdmin">Текущий администратор (для защитных проверок).</param>
        public UsersTabPage(Users currentAdmin)
        {
            InitializeComponent();
            _currentAdmin = currentAdmin;
            LoadData();
            this.IsVisibleChanged += (s, e) => { if ((bool)e.NewValue) LoadData(); };
        }

        /// <summary>Роль «Admin» в справочнике ролей.</summary>
        private const int AdminRoleId = 1;

        /// <summary>Загрузка/обновление списка пользователей из базы.</summary>
        private void LoadData()
        {
            using (var db = DbHelper.GetContext())
            {
                DataGridUsers.ItemsSource = db.Users.Include(u => u.UserRoles).ToList();
            }
        }

        /// <summary>Переход к созданию нового пользователя.</summary>
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditUserPage(null, _currentAdmin));
        }

        /// <summary>Переход к редактированию; чужого администратора редактировать нельзя.</summary>
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var user = (sender as Button).DataContext as Users;

            // Чужую учетную запись администратора редактировать нельзя
            if (user.RoleId == AdminRoleId && user.UserId != _currentAdmin.UserId)
            {
                MessageHelper.Warning("Нельзя редактировать учетную запись другого администратора.");
                return;
            }

            NavigationService.Navigate(new AddEditUserPage(user, _currentAdmin));
        }

        /// <summary>Удаление пользователей с защитами (себя и чужих админов удалять нельзя).</summary>
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var usersToDelete = DataGridUsers.SelectedItems.Cast<Users>().ToList();
            if (usersToDelete.Count == 0)
            {
                MessageHelper.Warning("Выберите пользователей для удаления!");
                return;
            }

            // Администратор не может удалить собственную учетную запись
            if (usersToDelete.Any(u => u.UserId == _currentAdmin.UserId))
            {
                MessageHelper.Warning("Нельзя удалить собственную учетную запись!");
                return;
            }

            // Чужие учетные записи администраторов удалять нельзя
            if (usersToDelete.Any(u => u.RoleId == AdminRoleId))
            {
                MessageHelper.Warning("Нельзя удалить учетную запись другого администратора!");
                return;
            }

            if (MessageHelper.Confirm($"Удалить {usersToDelete.Count} пользователей?\nВсе их заказы также будут удалены!"))
            {
                using (var db = DbHelper.GetContext())
                {
                    foreach (var u in usersToDelete)
                    {
                        var userInDb = db.Users.Find(u.UserId);
                        if (userInDb != null) db.Users.Remove(userInDb);
                    }
                    db.SaveChanges();
                }
                LoadData();
            }
        }
    }
}
