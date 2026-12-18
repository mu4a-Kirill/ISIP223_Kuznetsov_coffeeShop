using ISIP223_Kuznetsov_coffeeShop.Helpers;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Простые справочники: категории товаров, должности, статусы заказов.
    /// Добавление и удаление записей прямо на странице.
    /// </summary>
    public partial class ReferencesPage : Page
    {
        public ReferencesPage()
        {
            InitializeComponent();
            LoadAll();
            this.IsVisibleChanged += (s, e) => { if ((bool)e.NewValue) LoadAll(); };
        }

        /// <summary>Загрузка всех трёх справочников из базы.</summary>
        private void LoadAll()
        {
            using (var db = DbHelper.GetContext())
            {
                DataGridCategories.ItemsSource = db.Categories.ToList();
                DataGridPositions.ItemsSource = db.Positions.ToList();
                DataGridStatuses.ItemsSource = db.OrderStatuses.ToList();
            }
        }

        // ===== Категории =====
        /// <summary>Добавление категории (с защитой от дубликатов на уровне БД).</summary>
        private void BtnAddCategory_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbNewCategory.Text))
            {
                MessageHelper.Warning("Введите название категории!");
                return;
            }

            try
            {
                using (var db = DbHelper.GetContext())
                {
                    db.Categories.Add(new Categories { Name = TbNewCategory.Text.Trim() });
                    db.SaveChanges();
                }
                TbNewCategory.Clear();
                LoadAll();
            }
            catch (System.Exception ex)
            {
                MessageHelper.Error("Ошибка: такая категория уже существует?\n" + ex.Message);
            }
        }

        /// <summary>Удаление категории; запрещено, если к ней привязаны товары.</summary>
        private void BtnDeleteCategory_Click(object sender, RoutedEventArgs e)
        {
            var category = DataGridCategories.SelectedItem as Categories;
            if (category == null)
            {
                MessageHelper.Warning("Выберите категорию для удаления!");
                return;
            }

            if (!MessageHelper.Confirm($"Удалить категорию «{category.Name}»?")) return;

            try
            {
                using (var db = DbHelper.GetContext())
                {
                    var inDb = db.Categories.Find(category.CategoryId);
                    if (inDb != null) db.Categories.Remove(inDb);
                    db.SaveChanges();
                }
                LoadAll();
            }
            catch (System.Exception)
            {
                MessageHelper.Error("Нельзя удалить категорию: к ней привязаны товары.\nСначала перенесите или удалите эти товары.");
            }
        }

        // ===== Должности =====
        /// <summary>Добавление должности (с защитой от дубликатов на уровне БД).</summary>
        private void BtnAddPosition_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbNewPosition.Text))
            {
                MessageHelper.Warning("Введите название должности!");
                return;
            }

            try
            {
                using (var db = DbHelper.GetContext())
                {
                    db.Positions.Add(new Positions { Title = TbNewPosition.Text.Trim() });
                    db.SaveChanges();
                }
                TbNewPosition.Clear();
                LoadAll();
            }
            catch (System.Exception ex)
            {
                MessageHelper.Error("Ошибка: такая должность уже существует?\n" + ex.Message);
            }
        }

        /// <summary>Удаление должности; запрещено, если к ней привязаны сотрудники.</summary>
        private void BtnDeletePosition_Click(object sender, RoutedEventArgs e)
        {
            var position = DataGridPositions.SelectedItem as Positions;
            if (position == null)
            {
                MessageHelper.Warning("Выберите должность для удаления!");
                return;
            }

            if (!MessageHelper.Confirm($"Удалить должность «{position.Title}»?")) return;

            try
            {
                using (var db = DbHelper.GetContext())
                {
                    var inDb = db.Positions.Find(position.PositionId);
                    if (inDb != null) db.Positions.Remove(inDb);
                    db.SaveChanges();
                }
                LoadAll();
            }
            catch (System.Exception)
            {
                MessageHelper.Error("Нельзя удалить должность: к ней привязаны сотрудники.");
            }
        }

        // ===== Статусы заказов =====
        /// <summary>Добавление статуса заказа (с защитой от дубликатов на уровне БД).</summary>
        private void BtnAddStatus_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbNewStatus.Text))
            {
                MessageHelper.Warning("Введите название статуса!");
                return;
            }

            try
            {
                using (var db = DbHelper.GetContext())
                {
                    db.OrderStatuses.Add(new OrderStatuses { StatusName = TbNewStatus.Text.Trim() });
                    db.SaveChanges();
                }
                TbNewStatus.Clear();
                LoadAll();
            }
            catch (System.Exception ex)
            {
                MessageHelper.Error("Ошибка: такой статус уже существует?\n" + ex.Message);
            }
        }

        /// <summary>Удаление статуса; запрещено, если к нему привязаны заказы.</summary>
        private void BtnDeleteStatus_Click(object sender, RoutedEventArgs e)
        {
            var status = DataGridStatuses.SelectedItem as OrderStatuses;
            if (status == null)
            {
                MessageHelper.Warning("Выберите статус для удаления!");
                return;
            }

            if (!MessageHelper.Confirm($"Удалить статус «{status.StatusName}»?")) return;

            try
            {
                using (var db = DbHelper.GetContext())
                {
                    var inDb = db.OrderStatuses.Find(status.StatusId);
                    if (inDb != null) db.OrderStatuses.Remove(inDb);
                    db.SaveChanges();
                }
                LoadAll();
            }
            catch (System.Exception)
            {
                MessageHelper.Error("Нельзя удалить статус: к нему привязаны заказы.");
            }
        }
    }
}
