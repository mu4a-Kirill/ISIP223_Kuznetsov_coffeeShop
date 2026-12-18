using ISIP223_Kuznetsov_coffeeShop.Helpers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Добавление/редактирование поставщика (администратор).
    /// Проверки: название и телефон обязательны, email — с символом @.
    /// </summary>
    public partial class AddEditSupplierPage : Page
    {
        /// <summary>Редактируемый поставщик (новый — с SupplierId = 0).</summary>
        private readonly Suppliers _currentSupplier;

        /// <summary>Заполняет поля при редактировании либо готовит новую запись.</summary>
        /// <param name="supplier">Поставщик для редактирования; null — создание нового.</param>
        public AddEditSupplierPage(Suppliers supplier)
        {
            InitializeComponent();

            if (supplier != null)
            {
                _currentSupplier = supplier;
                TbTitle.Text = "Редактирование поставщика";
                TbName.Text = supplier.Name;
                TbPhone.Text = supplier.Phone;
                TbEmail.Text = supplier.Email;
            }
            else
            {
                _currentSupplier = new Suppliers();
                TbTitle.Text = "Новый поставщик";
            }
        }

        /// <summary>Ограничение ввода телефона: только цифры и дефис.</summary>
        private void TbPhone_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text, 0) && e.Text != "-";
        }

        /// <summary>Валидация полей и сохранение поставщика в базу.</summary>
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbName.Text) || string.IsNullOrWhiteSpace(TbPhone.Text))
            {
                MessageHelper.Warning("Заполните название и телефон поставщика!");
                return;
            }

            string email = TbEmail.Text.Trim();
            if (!string.IsNullOrEmpty(email) && !email.Contains("@"))
            {
                MessageHelper.Warning("Введите корректный Email (с символом @)!");
                return;
            }

            using (var db = DbHelper.GetContext())
            {
                _currentSupplier.Name = TbName.Text.Trim();
                _currentSupplier.Phone = TbPhone.Text.Trim();
                _currentSupplier.Email = string.IsNullOrEmpty(email) ? null : email;

                if (_currentSupplier.SupplierId == 0)
                    db.Suppliers.Add(_currentSupplier);
                else
                {
                    var inDb = db.Suppliers.Find(_currentSupplier.SupplierId);
                    if (inDb != null)
                    {
                        inDb.Name = _currentSupplier.Name;
                        inDb.Phone = _currentSupplier.Phone;
                        inDb.Email = _currentSupplier.Email;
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
