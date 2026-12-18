using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace ISIP223_Kuznetsov_coffeeShop.Helpers
{
    /// <summary>
    /// Хэширование паролей и генерация капчи (отдельные методы по методичке).
    /// </summary>
    public static class SecurityHelper
    {
        /// <summary>Хэширование пароля алгоритмом SHA1.</summary>
        public static string GetHash(string password)
        {
            using (var hash = SHA1.Create())
            {
                return string.Concat(hash.ComputeHash(Encoding.UTF8.GetBytes(password))
                    .Select(x => x.ToString("X2")));
            }
        }

        /// <summary>Генерация случайной капчи из букв и цифр (без похожих символов 0/O, 1/I).</summary>
        public static string GenerateCaptcha(int length = 5)
        {
            const string chars = "ABCDEFGHKMNPQRSTUVWXYZ23456789";
            var random = new Random();
            var captcha = new StringBuilder(length);
            for (int i = 0; i < length; i++)
            {
                captcha.Append(chars[random.Next(chars.Length)]);
            }
            return captcha.ToString();
        }
    }
}
