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
    /// Регистрация нового пользователя (только роль User).
    /// Пароль: минимум 6 символов, английская раскладка, хотя бы одна цифра;
    /// в базе хранится SHA1-хэш. Подсказки полей скрываются при вводе.
    /// </summary>
    public partial class RegPage : Page
    {
        public RegPage()
        {
            InitializeComponent();
        }

        /// <summary>Скрывает подсказку логина при вводе текста.</summary>
        private void TbLogin_TextChanged(object sender, TextChangedEventArgs e)
        {
            LblLoginHint.Visibility = string.IsNullOrEmpty(TbLogin.Text) ? Visibility.Visible : Visibility.Hidden;
        }

        /// <summary>Скрывает подсказку ФИО при вводе текста.</summary>
        private void TbFullName_TextChanged(object sender, TextChangedEventArgs e)
        {
            LblFioHint.Visibility = string.IsNullOrEmpty(TbFullName.Text) ? Visibility.Visible : Visibility.Hidden;
        }

        /// <summary>Скрывает подсказку пароля при вводе.</summary>
        private void PbPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            LblPassHint.Visibility = string.IsNullOrEmpty(PbPassword.Password) ? Visibility.Visible : Visibility.Hidden;
        }

        /// <summary>Скрывает подсказку подтверждения пароля при вводе.</summary>
        private void PbPasswordConfirm_PasswordChanged(object sender, RoutedEventArgs e)
        {
            LblPassConfirmHint.Visibility = string.IsNullOrEmpty(PbPasswordConfirm.Password) ? Visibility.Visible : Visibility.Hidden;
        }

        /// <summary>Возврат на страницу авторизации.</summary>
        private void BtnBackToAuth_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
        /// <summary>Валидация полей и создание учётной записи с ролью User.</summary>
        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbLogin.Text) ||
                string.IsNullOrWhiteSpace(TbFullName.Text) ||
                string.IsNullOrEmpty(PbPassword.Password) ||
                string.IsNullOrEmpty(PbPasswordConfirm.Password))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = DbHelper.GetContext())
            {
                var existingUser = db.Users.FirstOrDefault(u => u.Login == TbLogin.Text);
                if (existingUser != null)
                {
                    MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка");
                    return;
                }
            }

            if (PbPassword.Password.Length < 6)
            {
                MessageBox.Show("Пароль слишком короткий, должно быть минимум 6 символов!", "Ошибка");
                return;
            }

            bool hasNumber = false;
            bool isEnglishOnly = true;

            for (int i = 0; i < PbPassword.Password.Length; i++)
            {
                char c = PbPassword.Password[i];

                if (c >= '0' && c <= '9')
                    hasNumber = true;
                else if (!((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')))
                    isEnglishOnly = false;
            }

            if (!isEnglishOnly)
            {
                MessageBox.Show("Используйте только английскую раскладку!", "Ошибка");
                return;
            }
            if (!hasNumber)
            {
                MessageBox.Show("Пароль должен содержать хотя бы одну цифру!", "Ошибка");
                return;
            }

            if (PbPassword.Password != PbPasswordConfirm.Password)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка");
                return;
            }

            try
            {
                using (var db = DbHelper.GetContext())
                {
                    int selectedRoleId = 3; // новые пользователи регистрируются только с ролью User

                    var newUser = new Users
                    {
                        Login = TbLogin.Text,
                        Password = SecurityHelper.GetHash(PbPassword.Password),
                        FullName = TbFullName.Text,
                        RoleId = selectedRoleId,
                        Theme = "Light" // обязательное поле в БД, EF про БД-дефолт не знает
                    };

                    db.Users.Add(newUser);
                    db.SaveChanges();

                    MessageBox.Show("Пользователь успешно зарегистрирован!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    NavigationService.GoBack();
                }
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var details = string.Join("\n", ex.EntityValidationErrors
                    .SelectMany(err => err.ValidationErrors)
                    .Select(v => $"{v.PropertyName}: {v.ErrorMessage}"));
                MessageBox.Show("Ошибка валидации:\n" + details, "Ошибка");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка");
            }
        }
    }
}
