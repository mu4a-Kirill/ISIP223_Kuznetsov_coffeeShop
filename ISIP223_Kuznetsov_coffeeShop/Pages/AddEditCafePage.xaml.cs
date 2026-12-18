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

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Добавление/редактирование кофейни (администратор).
    /// </summary>
    public partial class AddEditCafePage : Page
    {
        /// <summary>Редактируемая кофейня (новая — с CafeId = 0).</summary>
        private Cafes _currentCafe;

        /// <summary>Заполняет поля при редактировании либо готовит новую запись.</summary>
        /// <param name="cafe">Кофейня для редактирования; null — создание новой.</param>
        public AddEditCafePage(Cafes cafe)
        {
            InitializeComponent();

            if (cafe != null)
            {
                _currentCafe = cafe;
                TbTitle.Text = "Редактирование кофейни";
                TbName.Text = cafe.Name;
                TbAddress.Text = cafe.Address;
                TbPhone.Text = cafe.Phone;
            }
            else
            {
                _currentCafe = new Cafes();
                TbTitle.Text = "Новая кофейня";
            }
        }

        /// <summary>Валидация полей и сохранение кофейни в базу.</summary>
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbName.Text) || string.IsNullOrWhiteSpace(TbAddress.Text) || string.IsNullOrWhiteSpace(TbPhone.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка");
                return;
            }

            using (var db = new DB_Kuznetsov_coffeeShopEntities())
            {
                _currentCafe.Name = TbName.Text.Trim();
                _currentCafe.Address = TbAddress.Text.Trim();
                _currentCafe.Phone = TbPhone.Text.Trim();

                if (_currentCafe.CafeId == 0)
                    db.Cafes.Add(_currentCafe);
                else
                {
                    var cafeInDb = db.Cafes.Find(_currentCafe.CafeId);
                    if (cafeInDb != null)
                    {
                        cafeInDb.Name = _currentCafe.Name;
                        cafeInDb.Address = _currentCafe.Address;
                        cafeInDb.Phone = _currentCafe.Phone;
                    }
                }

                try
                {
                    db.SaveChanges();
                    MessageBox.Show("Данные сохранены!", "Успех");
                    NavigationService.GoBack();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }

        /// <summary>Возврат к списку без сохранения.</summary>
        private void BtnCancel_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();
    }
}