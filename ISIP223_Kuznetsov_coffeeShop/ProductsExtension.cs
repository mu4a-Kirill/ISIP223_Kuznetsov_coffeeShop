namespace ISIP223_Kuznetsov_coffeeShop
{
    /// <summary>
    /// Расширение сгенерированной сущности Products:
    /// путь к картинке товара для отображения в меню.
    /// Если у товара задано своё фото (колонка Photo) — используется оно,
    /// иначе подставляется картинка по категории.
    /// </summary>
    public partial class Products
    {
        /// <summary>
        /// Путь к изображению товара для привязки в меню.
        /// Своя картинка (колонка Photo) или заглушка по категории.
        /// </summary>
        public string PhotoPath
        {
            get
            {
                string file;
                if (!string.IsNullOrEmpty(Photo))
                {
                    file = Photo;
                }
                else
                {
                    switch (CategoryId)
                    {
                        case 1: file = "coffee.png"; break;    // Кофе
                        case 2: file = "dessert.png"; break;   // Десерты
                        case 3: file = "bakery.png"; break;    // Выпечка
                        case 4: file = "cold.png"; break;      // Холодные напитки
                        default: file = "default.png"; break;
                    }
                }
                return $"pack://application:,,,/res/products/{file}";
            }
        }
    }
}
