using ISIP223_Kuznetsov_coffeeShop.Helpers;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP223_Kuznetsov_coffeeShop.Pages
{
    /// <summary>
    /// Добавление/редактирование сотрудника (администратор).
    /// Проверки: ФИО, должность и кофейня обязательны,
    /// дата приёма не в будущем, зарплата — неотрицательное число.
    /// </summary>
    public partial class AddEditEmployeePage : Page
    {
        /// <summary>Редактируемый сотрудник (новый — с EmployeeId = 0).</summary>
        private readonly Employees _currentEmployee;

        /// <summary>Загружает справочники и заполняет поля при редактировании.</summary>
        /// <param name="employee">Сотрудник для редактирования; null — создание нового.</param>
        public AddEditEmployeePage(Employees employee)
        {
            InitializeComponent();

            using (var db = DbHelper.GetContext())
            {
                CmbPosition.ItemsSource = db.Positions.ToList();
                CmbCafe.ItemsSource = db.Cafes.ToList();
            }

            if (employee != null)
            {
                _currentEmployee = employee;
                TbTitle.Text = "Редактирование сотрудника";

                TbFullName.Text = employee.FullName;
                CmbPosition.SelectedValue = employee.PositionId;
                CmbCafe.SelectedValue = employee.CafeId;
                DpHireDate.SelectedDate = employee.HireDate;
                TbSalary.Text = employee.Salary.ToString();
            }
            else
            {
                _currentEmployee = new Employees();
                TbTitle.Text = "Новый сотрудник";
                DpHireDate.SelectedDate = System.DateTime.Today;
            }
        }

        /// <summary>Валидация полей и сохранение сотрудника в базу.</summary>
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbFullName.Text))
            {
                MessageHelper.Warning("Введите ФИО сотрудника!");
                return;
            }

            if (CmbPosition.SelectedValue == null || CmbCafe.SelectedValue == null)
            {
                MessageHelper.Warning("Выберите должность и кофейню!");
                return;
            }

            if (DpHireDate.SelectedDate == null)
            {
                MessageHelper.Warning("Выберите дату приёма на работу!");
                return;
            }

            if (DpHireDate.SelectedDate.Value > System.DateTime.Today)
            {
                MessageHelper.Warning("Дата приёма не может быть в будущем!");
                return;
            }

            if (!decimal.TryParse(TbSalary.Text, out decimal salary) || salary < 0 || salary > 10000000)
            {
                MessageHelper.Warning("Введите корректную зарплату (от 0 до 10 000 000)!");
                return;
            }

            using (var db = DbHelper.GetContext())
            {
                _currentEmployee.FullName = TbFullName.Text.Trim();
                _currentEmployee.PositionId = (int)CmbPosition.SelectedValue;
                _currentEmployee.CafeId = (int)CmbCafe.SelectedValue;
                _currentEmployee.HireDate = DpHireDate.SelectedDate.Value;
                _currentEmployee.Salary = salary;

                if (_currentEmployee.EmployeeId == 0)
                    db.Employees.Add(_currentEmployee);
                else
                {
                    var inDb = db.Employees.Find(_currentEmployee.EmployeeId);
                    if (inDb != null)
                    {
                        inDb.FullName = _currentEmployee.FullName;
                        inDb.PositionId = _currentEmployee.PositionId;
                        inDb.CafeId = _currentEmployee.CafeId;
                        inDb.HireDate = _currentEmployee.HireDate;
                        inDb.Salary = _currentEmployee.Salary;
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
