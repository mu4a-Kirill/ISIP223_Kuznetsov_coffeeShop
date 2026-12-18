namespace ISIP223_Kuznetsov_coffeeShop.Helpers
{
    /// <summary>
    /// Отдельный метод получения контекста базы данных (по методичке).
    /// Вместо "new DB_Kuznetsov_coffeeShopEntities()" везде используем DbHelper.GetContext().
    /// </summary>
    public static class DbHelper
    {
        /// <summary>Создает новый контекст базы данных DB_Kuznetsov_coffeeShop.</summary>
        public static DB_Kuznetsov_coffeeShopEntities GetContext()
        {
            return new DB_Kuznetsov_coffeeShopEntities();
        }
    }
}
