namespace ISIP223_Kuznetsov_coffeeShop
{
    /// <summary>
    /// Человекочитаемое отображение сущностей в выпадающих списках.
    /// Без переопределения ToString() ComboBox показывает имя класса
    /// (например, System.Data.Entity.DynamicProxies.UserRoles_...).
    /// </summary>
    public partial class UserRoles
    {
        public override string ToString() => RoleName;
    }

    public partial class OrderStatuses
    {
        public override string ToString() => StatusName;
    }

    public partial class Categories
    {
        public override string ToString() => Name;
    }

    public partial class Cafes
    {
        public override string ToString() => Name;
    }

    public partial class Positions
    {
        public override string ToString() => Title;
    }

    public partial class Products
    {
        public override string ToString() => Name;
    }

    public partial class Suppliers
    {
        public override string ToString() => Name;
    }
}
