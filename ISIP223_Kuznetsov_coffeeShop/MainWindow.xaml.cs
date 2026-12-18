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
using System.Security.Cryptography;

namespace ISIP223_Kuznetsov_coffeeShop
{

    /// <summary>
    /// Главное окно приложения: хостит фрейм навигации,
    /// переключает светлую/тёмную тему, показывает текущее время.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>Признак активной тёмной темы.</summary>
        private bool isDarkTheme = false;

        public MainWindow()
        {
            InitializeComponent();

            MainFrame.Navigated += MainFrame_Navigated;
        }

        /// <summary>Показывает/прячет кнопку «Назад» в зависимости от журнала навигации.</summary>
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                ButtonBack.Visibility = Visibility.Visible;
            }
            else
            {
                ButtonBack.Visibility = Visibility.Hidden;
            }
        }

        /// <summary>Начальная страница (авторизация), восстановление темы, запуск часов.</summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AuthPage());

            if (Properties.Settings.Default.IsDarkTheme)
            {
                isDarkTheme = true;
                ChangeTheme("DarkTheme.xaml");
            }

            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = new TimeSpan(0, 0, 1);
            timer.IsEnabled = true;
            timer.Tick += (o, t) => { Time.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"); };
            timer.Start();
        }

        /// <summary>Возврат на предыдущую страницу.</summary>
        private void ButtonBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }

        /// <summary>Переключение темы оформления с сохранением выбора в настройках.</summary>
        private void ButtonTheme_Click(object sender, RoutedEventArgs e)
        {
            isDarkTheme = !isDarkTheme;
            string themeUri = isDarkTheme ? "DarkTheme.xaml" : "LightTheme.xaml";

            ChangeTheme(themeUri);

            Properties.Settings.Default.IsDarkTheme = isDarkTheme;
            Properties.Settings.Default.Save();
        }

        /// <summary>Применяет словарь ресурсов темы ко всему приложению.</summary>
        /// <param name="themeUri">Имя файла темы (LightTheme.xaml / DarkTheme.xaml).</param>
        private void ChangeTheme(string themeUri)
        {
            var uri = new Uri(themeUri, UriKind.Relative);
            ResourceDictionary resourceDict = Application.LoadComponent(uri) as ResourceDictionary;
            Application.Current.Resources.Clear();
            Application.Current.Resources.MergedDictionaries.Add(resourceDict);
        }

        /// <summary>Закрытие приложения по кнопке.</summary>
        private void ButtonExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        /// <summary>Подтверждение выхода из приложения.</summary>
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var result = MessageBox.Show("Вы действительно хотите выйти из приложения?",
                                         "Подтверждение выхода",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Question);

            if (result == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}