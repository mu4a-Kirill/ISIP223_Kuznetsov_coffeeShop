using ISIP223_Kuznetsov_coffeeShop.Helpers;
using System;
using System.Collections.Generic;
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
    /// Добавление/редактирование пользователя (администратор).
    /// Пароль хранится только в виде SHA1-хэша; при редактировании
    /// пустое поле пароля означает «оставить старый».
    /// Смена роли собственной учётной записи заблокирована.
    /// </summary>
    public partial class AddEditUserPage : Page
    {
        /// <summary>Редактируемый пользователь (новый — с UserId = 0).</summary>
        private Users _currentUser;

        /// <summary>Администратор, открывший страницу (для защиты своей роли).</summary>
        private readonly Users _currentAdmin;

        /// <summary>Загружает роли и заполняет поля при редактировании.</summary>
        /// <param name="user">Пользователь для редактирования; null — создание нового.</param>
        /// <param name="currentAdmin">Текущий администратор (защита от смены своей роли).</param>
        public AddEditUserPage(Users user, Users currentAdmin = null)
        {
            InitializeComponent();
            _currentAdmin = currentAdmin;

            using (var db = new DB_Kuznetsov_coffeeShopEntities())
            {
                CmbRole.ItemsSource = db.UserRoles.ToList();
            }

            if (user != null)
            {
                _currentUser = user;
                TbTitle.Text = "Редактирование пользователя";
                TbLogin.Text = user.Login;
                TbFullName.Text = user.FullName;
                CmbRole.SelectedValue = user.RoleId;

                LblPassword.Content = "Новый пароль";

                // Администратор не может понизить роль самому себе
                if (currentAdmin != null && user.UserId == currentAdmin.UserId)
                {
                    CmbRole.IsEnabled = false;
                    CmbRole.ToolTip = "Нельзя изменить роль собственной учетной записи";
                }
            }
            else
            {
                _currentUser = new Users();
                TbTitle.Text = "Новый пользователь";
                LblPassword.Content = "Пароль";
            }

            DataContext = _currentUser;
        }

        /// <summary>Валидация полей, хэширование пароля и сохранение пользователя.</summary>
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string login = TbLogin.Text.Trim();
            string fio = TbFullName.Text.Trim();
            var selectedRole = CmbRole.SelectedItem as UserRoles;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(fio) || selectedRole == null)
            {
                MessageBox.Show("Заполните все поля и выберите роль!", "Ошибка");
                return;
            }

            if (_currentUser.UserId == 0 && string.IsNullOrEmpty(PbPassword.Password))
            {
                MessageBox.Show("Для нового пользователя необходимо задать пароль!", "Ошибка");
                return;
            }

            using (var db = new DB_Kuznetsov_coffeeShopEntities())
            {
                _currentUser.Login = login;
                _currentUser.FullName = fio;
                _currentUser.RoleId = selectedRole.RoleId;

                if (_currentUser.UserId == 0)
                {
                    _currentUser.Password = SecurityHelper.GetHash(PbPassword.Password);
                    _currentUser.Theme = "Light"; 
                    db.Users.Add(_currentUser);
                }
                else
                {

                    var userInDb = db.Users.Find(_currentUser.UserId);
                    if (userInDb != null)
                    {
                        userInDb.Login = login;
                        userInDb.FullName = fio;
                        userInDb.RoleId = selectedRole.RoleId;
                        if (!string.IsNullOrEmpty(PbPassword.Password))
                        {
                            userInDb.Password = SecurityHelper.GetHash(PbPassword.Password);
                        }
                    }
                }

                try
                {
                    db.SaveChanges();
                    MessageBox.Show("Данные сохранены!", "Успех");
                    NavigationService.GoBack();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
                }
            }
        }

        /// <summary>Возврат к списку без сохранения.</summary>
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}