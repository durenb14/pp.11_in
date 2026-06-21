using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using TimeTrackingApp.Models;
using TimeTrackingApp.Services;

namespace TimeTrackingApp.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly DatabaseService _databaseService;

        public ObservableCollection<Employee> Employees { get; set; }
        public ObservableCollection<CalendarDay> CalendarDays { get; set; }
        public ObservableCollection<TimesheetRecord> Timesheets { get; set; }

        public ObservableCollection<LookupItem> Departments { get; set; }
        public ObservableCollection<LookupItem> Positions { get; set; }

        #region Поля ввода для Нового Сотрудника
        private string _newLastName;
        public string NewLastName { get => _newLastName; set { _newLastName = value; OnPropertyChanged(); } }

        private string _newFirstName;
        public string NewFirstName { get => _newFirstName; set { _newFirstName = value; OnPropertyChanged(); } }

        private string _newMiddleName;
        public string NewMiddleName { get => _newMiddleName; set { _newMiddleName = value; OnPropertyChanged(); } }

        private LookupItem _selectedDepartment;
        public LookupItem SelectedDepartment { get => _selectedDepartment; set { _selectedDepartment = value; OnPropertyChanged(); } }

        private LookupItem _selectedPosition;
        public LookupItem SelectedPosition { get => _selectedPosition; set { _selectedPosition = value; OnPropertyChanged(); } }
        #endregion

        #region Поля ввода для Новой Записи Табеля
        private Employee _selectedTimesheetEmployee;
        public Employee SelectedTimesheetEmployee { get => _selectedTimesheetEmployee; set { _selectedTimesheetEmployee = value; OnPropertyChanged(); } }

        private DateTime _selectedTimesheetDate = DateTime.Now;
        public DateTime SelectedTimesheetDate { get => _selectedTimesheetDate; set { _selectedTimesheetDate = value; OnPropertyChanged(); } }

        private string _newHoursWorked;
        public string NewHoursWorked { get => _newHoursWorked; set { _newHoursWorked = value; OnPropertyChanged(); } }
        #endregion

        public ICommand AddEmployeeCommand { get; }
        public ICommand AddTimesheetCommand { get; }

        public MainViewModel()
        {
            _databaseService = new DatabaseService();

            Employees = new ObservableCollection<Employee>();
            CalendarDays = new ObservableCollection<CalendarDay>();
            Timesheets = new ObservableCollection<TimesheetRecord>();
            Departments = new ObservableCollection<LookupItem>();
            Positions = new ObservableCollection<LookupItem>();

            AddEmployeeCommand = new RelayCommand(ExecuteAddEmployee, CanAddEmployee);
            AddTimesheetCommand = new RelayCommand(ExecuteAddTimesheet, CanAddTimesheet);

            LoadData();
        }

        public void LoadData()
        {
            Employees.Clear();
            foreach (var emp in _databaseService.GetEmployeesWithDetails()) Employees.Add(emp);

            CalendarDays.Clear();
            foreach (var day in _databaseService.GetCalendarDays()) CalendarDays.Add(day);

            Timesheets.Clear();
            foreach (var ts in _databaseService.GetTimesheetsWithDetails()) Timesheets.Add(ts);

            if (Departments.Count == 0)
            {
                foreach (var d in _databaseService.GetDepartments()) Departments.Add(d);
                foreach (var p in _databaseService.GetPositions()) Positions.Add(p);
            }
        }

        private bool CanAddEmployee(object p) => !string.IsNullOrWhiteSpace(NewLastName) && !string.IsNullOrWhiteSpace(NewFirstName) && SelectedDepartment != null && SelectedPosition != null;
        private void ExecuteAddEmployee(object p)
        {
            try
            {
                _databaseService.AddEmployee(NewLastName, NewFirstName, NewMiddleName, SelectedDepartment.Id, SelectedPosition.Id);
                LoadData(); 

                NewLastName = NewFirstName = NewMiddleName = string.Empty;
                SelectedDepartment = null;
                SelectedPosition = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}");
            }
        }


        private bool CanAddTimesheet(object p) => SelectedTimesheetEmployee != null && double.TryParse(NewHoursWorked, out _);
        private void ExecuteAddTimesheet(object p)
        {
            try
            {
                double hours = double.Parse(NewHoursWorked);
                string formattedDate = SelectedTimesheetDate.ToString("yyyy-MM-dd");

                _databaseService.AddTimesheetRecord(SelectedTimesheetEmployee.Id, formattedDate, hours);
                LoadData();

                NewHoursWorked = string.Empty;
                SelectedTimesheetEmployee = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления в табель: {ex.Message}");
            }
        }
    }
}