using System.Windows;

namespace ISIP223_Kuznetsov_coffeeShop.Helpers
{
    /// <summary>
    /// Единый вывод сообщений пользователю (отдельные методы по методичке).
    /// </summary>
    public static class MessageHelper
    {
        /// <summary>Информационное сообщение (успешное действие).</summary>
        public static void Info(string text)
        {
            MessageBox.Show(text, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>Предупреждение (некорректный ввод, запрещенное действие).</summary>
        public static void Warning(string text)
        {
            MessageBox.Show(text, "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        /// <summary>Сообщение об ошибке (исключения, сбои сохранения).</summary>
        public static void Error(string text)
        {
            MessageBox.Show(text, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        /// <summary>Запрос подтверждения действия (выход, удаление и т.д.).</summary>
        public static bool Confirm(string text)
        {
            return MessageBox.Show(text, "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question)
                   == MessageBoxResult.Yes;
        }
    }
}
