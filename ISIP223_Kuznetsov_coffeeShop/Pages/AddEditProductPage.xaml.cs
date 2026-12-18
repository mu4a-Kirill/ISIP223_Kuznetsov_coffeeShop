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
    /// Добавление/редактирование товара (администратор).
    /// Проверки: название обязательно, цена и остаток — неотрицательные числа,
    /// категория выбирается из справочника.
    /// </summary>
    public partial class AddEditProductPage : Page
    {
        /// <summary>Редактируемый товар (новый — с ProductId = 0).</summary>
        private Products _currentProduct;

        /// <summary>Загружает категории и заполняет поля при редактировании.</summary>
        /// <param name="product">Товар для редактирования; null — создание нового.</param>
        public AddEditProductPage(Products product)
        {
            InitializeComponent();

            using (var db = new DB_Kuznetsov_coffeeShopEntities())
            {
                CmbCategory.ItemsSource = db.Categories.ToList();
            }

            if (product != null)
            {
                _currentProduct = product;
                TbTitle.Text = "Редактирование товара";

                TbName.Text = product.Name;
                CmbCategory.SelectedValue = product.CategoryId;
                TbCost.Text = product.Cost.ToString();
                TbStock.Text = product.StockQuantity.ToString();
            }
            else
            {
                _currentProduct = new Products();
                TbTitle.Text = "Новый товар";
            }
        }

        /// <summary>Валидация полей и сохранение товара в базу.</summary>
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbName.Text))
            {
                MessageBox.Show("Введите название товара!", "Ошибка");
                return;
            }

            if (!decimal.TryParse(TbCost.Text, out decimal cost) || cost < 0)
            {
                MessageBox.Show("Введите корректную цену (число больше или равно 0)!", "Ошибка");
                return;
            }

            if (!int.TryParse(TbStock.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Введите корректное количество (целое число больше или равно 0)!", "Ошибка");
                return;
            }

            if (CmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Выберите категорию товара!", "Ошибка");
                return;
            }

            using (var db = new DB_Kuznetsov_coffeeShopEntities())
            {
                _currentProduct.Name = TbName.Text.Trim();
                _currentProduct.CategoryId = (int)CmbCategory.SelectedValue;
                _currentProduct.Cost = cost;
                _currentProduct.StockQuantity = stock;

                if (_currentProduct.ProductId == 0) 
                {
                    db.Products.Add(_currentProduct);
                }
                else
                {
                    var inDb = db.Products.Find(_currentProduct.ProductId);
                    if (inDb != null)
                    {
                        inDb.Name = _currentProduct.Name;
                        inDb.CategoryId = _currentProduct.CategoryId;
                        inDb.Cost = _currentProduct.Cost;
                        inDb.StockQuantity = _currentProduct.StockQuantity;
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
                    MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка");
                }
            }
        }

        /// <summary>Возврат к списку без сохранения.</summary>
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}