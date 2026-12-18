using ISIP223_Kuznetsov_coffeeShop.Helpers;
using ISIP223_Kuznetsov_coffeeShop.Pages;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP223_Kuznetsov_coffeeShop
{
    /// <summary>
    /// Страница авторизации с хэшированием пароля,
    /// защитой от подбора (капча после 3 неудачных попыток)
    /// и разграничением по 3 ролям: Admin, Manager, User.
    /// Дополнительно предусмотрен гостевой режим (просмотр каталога без входа).
    /// </summary>
    public partial class AuthPage : Page
    {
        private const int MaxFailedAttempts = 3;
        private int failedAttempts = 0;

        public AuthPage()
        {
            InitializeComponent();
            Loaded += AuthPage_Loaded;
        }

        /// <summary>
        /// При показе страницы входа очищаем журнал навигации,
        /// чтобы кнопкой «Назад» нельзя было вернуться в аккаунт после выхода.
        /// </summary>
        private void AuthPage_Loaded(object sender, RoutedEventArgs e)
        {
            while (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.RemoveBackEntry();
            }
        }

        private void ButtonEnter_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TextBoxLogin.Text) || string.IsNullOrEmpty(PasswordBox.Password))
            {
                MessageHelper.Warning("Заполните логин и пароль!");
                return;
            }

            string hashedPassword = SecurityHelper.GetHash(PasswordBox.Password);

            using (var db = DbHelper.GetContext())
            {
                var user = db.Users.FirstOrDefault(u => u.Login == TextBoxLogin.Text
                                                     && u.Password == hashedPassword);

                if (user == null)
                {
                    failedAttempts++;
                    MessageHelper.Error($"Пользователь с такими данными не найден!\nНеудачных попыток: {failedAttempts}");

                    if (failedAttempts >= MaxFailedAttempts)
                    {
                        CaptchaSwitch(true);
                        CaptchaChange();
                    }
                    return;
                }

                MessageHelper.Info($"Добро пожаловать, {user.FullName}!");
                failedAttempts = 0;

                // Разграничение по ролям: 1 — Admin, 2 — Manager, 3 — User
                switch (user.RoleId)
                {
                    case 1:
                        NavigationService.Navigate(new AdminPage(user));
                        break;
                    case 2:
                        NavigationService.Navigate(new ManagerPage(user));
                        break;
                    default:
                        NavigationService.Navigate(new UserPage(user));
                        break;
                }
            }
        }

        private void ButtonReg_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegPage());
        }

        /// <summary>Гостевой режим: каталог в режиме «только чтение», без учётной записи.</summary>
        private void ButtonGuest_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UserPage(null));
        }

        /// <summary>Генерация и вывод новой капчи.</summary>
        private void CaptchaChange()
        {
            captcha.Text = SecurityHelper.GenerateCaptcha();
        }

        /// <summary>Показать/скрыть капчу и заблокировать поля входа.</summary>
        private void CaptchaSwitch(bool showCaptcha)
        {
            TextBoxLogin.IsEnabled = !showCaptcha;
            PasswordBox.IsEnabled = !showCaptcha;
            ButtonEnter.IsEnabled = !showCaptcha;
            ButtonReg.IsEnabled = !showCaptcha;
            ButtonGuest.IsEnabled = !showCaptcha;

            var captchaVisibility = showCaptcha ? Visibility.Visible : Visibility.Collapsed;
            labelCaptcha.Visibility = captchaVisibility;
            captcha.Visibility = captchaVisibility;
            captchaInput.Visibility = captchaVisibility;
            submitCaptcha.Visibility = captchaVisibility;
        }

        private void submitCaptcha_Click(object sender, RoutedEventArgs e)
        {
            if (captchaInput.Text != captcha.Text)
            {
                MessageHelper.Error("Неверно введена капча!");
                CaptchaChange();
                captchaInput.Clear();
            }
            else
            {
                MessageHelper.Info("Капча введена успешно. Можете продолжить.");
                CaptchaSwitch(false);
                failedAttempts = 0;
                captchaInput.Clear();
            }
        }
    }
}
