using ISIP223_Kuznetsov_coffeeShop.Helpers;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Добавление/редактирование поставки.
    /// Новая поставка пополняет остаток товара на складе.
    /// </summary>
    public partial class AddEditSupplyPage : Page
    {
        /// <summary>Редактируемая поставка (новая — с SupplyId = 0).</summary>
        private readonly Supplies _currentSupply;

        /// <summary>Загружает справочники и заполняет поля при редактировании.</summary>
        /// <param name="supply">Поставка для редактирования; null — создание новой.</param>
        public AddEditSupplyPage(Supplies supply)
        {
            InitializeComponent();

            using (var db = DbHelper.GetContext())
            {
                CmbSupplier.ItemsSource = db.Suppliers.ToList();
                CmbCafe.ItemsSource = db.Cafes.ToList();
                CmbProduct.ItemsSource = db.Products.ToList();
            }

            if (supply != null)
            {
                _currentSupply = supply;
                TbTitle.Text = "Редактирование поставки";

                CmbSupplier.SelectedValue = supply.SupplierId;
                CmbCafe.SelectedValue = supply.CafeId;
                CmbProduct.SelectedValue = supply.ProductId;
                TbQuantity.Text = supply.Quantity.ToString();
                DpSupplyDate.SelectedDate = supply.SupplyDate;
            }
            else
            {
                _currentSupply = new Supplies();
                TbTitle.Text = "Новая поставка";
                DpSupplyDate.SelectedDate = System.DateTime.Today;
            }
        }

        /// <summary>Валидация полей, сохранение поставки и пополнение склада.</summary>
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CmbSupplier.SelectedValue == null || CmbCafe.SelectedValue == null || CmbProduct.SelectedValue == null)
            {
                MessageHelper.Warning("Выберите поставщика, кофейню и товар!");
                return;
            }

            if (!int.TryParse(TbQuantity.Text, out int quantity) || quantity <= 0 || quantity > 100000)
            {
                MessageHelper.Warning("Введите корректное количество (от 1 до 100 000)!");
                return;
            }

            if (DpSupplyDate.SelectedDate == null)
            {
                MessageHelper.Warning("Выберите дату поставки!");
                return;
            }

            using (var db = DbHelper.GetContext())
            {
                _currentSupply.SupplierId = (int)CmbSupplier.SelectedValue;
                _currentSupply.CafeId = (int)CmbCafe.SelectedValue;
                _currentSupply.ProductId = (int)CmbProduct.SelectedValue;
                _currentSupply.Quantity = quantity;
                _currentSupply.SupplyDate = DpSupplyDate.SelectedDate.Value;

                if (_currentSupply.SupplyId == 0)
                {
                    db.Supplies.Add(_currentSupply);

                    // Поставка пополняет остаток товара на складе
                    var product = db.Products.Find(_currentSupply.ProductId);
                    if (product != null) product.StockQuantity += quantity;
                }
                else
                {
                    var inDb = db.Supplies.Find(_currentSupply.SupplyId);
                    if (inDb != null)
                    {
                        inDb.SupplierId = _currentSupply.SupplierId;
                        inDb.CafeId = _currentSupply.CafeId;
                        inDb.ProductId = _currentSupply.ProductId;
                        inDb.Quantity = _currentSupply.Quantity;
                        inDb.SupplyDate = _currentSupply.SupplyDate;
                    }
                }

                try
                {
                    db.SaveChanges();
                    MessageHelper.Info("Данные сохранены!");
                    NavigationService.GoBack();
                }
                catch (System.Exception ex)
                {
                    MessageHelper.Error("Ошибка при сохранении: " + ex.Message);
                }
            }
        }

        /// <summary>Возврат к списку без сохранения.</summary>
        private void BtnCancel_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();
    }
}
