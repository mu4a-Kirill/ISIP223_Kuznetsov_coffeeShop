using ISIP223_Kuznetsov_coffeeShop.Helpers;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Личный кабинет: данные текущего пользователя и смена пароля.
    /// Смена пароля доступна только авторизованному пользователю,
    /// поэтому логин вводить не нужно — достаточно текущего пароля.
    /// </summary>
    public partial class ProfilePage : Page
    {
        private readonly Users _currentUser;

        public ProfilePage(Users user)
        {
            InitializeComponent();
            _currentUser = user;

            string roleName;
            using (var db = DbHelper.GetContext())
            {
                roleName = db.UserRoles
                    .Where(r => r.RoleId == _currentUser.RoleId)
                    .Select(r => r.RoleName)
                    .FirstOrDefault();
            }

            TbFio.Text = _currentUser.FullName;
            TbLogin.Text = $"Логин: {_currentUser.Login}";
            TbRole.Text = $"Роль: {roleName}";
        }

        private void BtnChangePass_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(PbOldPassword.Password) ||
                string.IsNullOrEmpty(PbNewPassword.Password) ||
                string.IsNullOrEmpty(PbConfirmPassword.Password))
            {
                MessageHelper.Warning("Заполните все поля!");
                return;
            }

            string hashedOldPass = SecurityHelper.GetHash(PbOldPassword.Password);

            using (var db = DbHelper.GetContext())
            {
                var userInDb = db.Users.Find(_currentUser.UserId);

                if (userInDb == null || userInDb.Password != hashedOldPass)
                {
                    MessageHelper.Error("Неверный текущий пароль!");
                    return;
                }

                if (PbNewPassword.Password.Length < 6)
                {
                    MessageHelper.Warning("Новый пароль слишком короткий (минимум 6 символов)!");
                    return;
                }

                bool hasNumber = false;
                bool isEnglish = true;
                foreach (char c in PbNewPassword.Password)
                {
                    if (c >= '0' && c <= '9') hasNumber = true;
                    else if (!((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'))) isEnglish = false;
                }

                if (!isEnglish)
                {
                    MessageHelper.Warning("Используйте только английскую раскладку!");
                    return;
                }
                if (!hasNumber)
                {
                    MessageHelper.Warning("Новый пароль должен содержать хотя бы одну цифру!");
                    return;
                }

                if (PbNewPassword.Password != PbConfirmPassword.Password)
                {
                    MessageHelper.Warning("Новые пароли не совпадают!");
                    return;
                }

                if (PbOldPassword.Password == PbNewPassword.Password)
                {
                    MessageHelper.Warning("Новый пароль не должен совпадать со старым! Придумайте другой.");
                    return;
                }

                userInDb.Password = SecurityHelper.GetHash(PbNewPassword.Password);
                db.SaveChanges();

                MessageHelper.Info("Пароль успешно изменён!");
                PbOldPassword.Clear();
                PbNewPassword.Clear();
                PbConfirmPassword.Clear();
            }
        }

        /// <summary>Выход из аккаунта с очисткой журнала навигации (на странице входа).</summary>
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageHelper.Confirm("Вы действительно хотите выйти из аккаунта?"))
            {
                NavigationService.Navigate(new AuthPage());
            }
        }
    }
}
