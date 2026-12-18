using System.Linq;

namespace ISIP223_Kuznetsov_coffeeShop
{
    /// <summary>
    /// Вычисляемые свойства заказа и позиций заказа.
    /// Вынесены из генерируемых файлов модели,
    /// чтобы не теряться при обновлении edmx из базы.
    /// </summary>
    public partial class Orders
    {
        /// <summary>Состав заказа одной строкой: «Эспрессо ×2; Латте ×1».</summary>
        public string ItemsText => OrderItems == null || OrderItems.Count == 0
            ? ""
            : string.Join("; ", OrderItems.Select(i => $"{i.Products?.Name} ×{i.Quantity}"));

        /// <summary>Общее количество единиц товара в заказе.</summary>
        public int TotalQuantity => OrderItems?.Sum(i => i.Quantity) ?? 0;

        /// <summary>Итоговая сумма заказа по ценам на момент оформления.</summary>
        public decimal TotalCost => OrderItems?.Sum(i => i.Price * i.Quantity) ?? 0m;
    }

    public partial class OrderItems
    {
        /// <summary>Позиция одной строкой — для списка корзины.</summary>
        public override string ToString()
        {
            return $"{Products?.Name} ×{Quantity} — {Price * Quantity:N2} руб.";
        }
    }
}
