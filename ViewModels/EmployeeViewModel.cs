using ReactiveUI;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using proekt.Models;
using proekt.Services;
using System;

namespace proekt.ViewModels
{
    public class EmployeeViewModel : ReactiveObject
    {
        private readonly EmployeeService _service;

        private ObservableCollection<Employee> _employees = new();
        public ObservableCollection<Employee> Employees
        {
            get => _employees;
            private set => this.RaiseAndSetIfChanged(ref _employees, value);
        }

        private Employee? _selectedEmployee;
        public Employee? SelectedEmployee
        {
            get => _selectedEmployee;
            set => this.RaiseAndSetIfChanged(ref _selectedEmployee, value);
        }

        private string _status = string.Empty;
        public string Status
        {
            get => _status;
            private set => this.RaiseAndSetIfChanged(ref _status, value);
        }

        public EmployeeViewModel(EmployeeService service)
        {
            _service = service;
            _ = InitializeAsync();
        }

        private async Task InitializeAsync()
        {
            await _service.EnsureSeedAsync();
            await LoadEmployees();
        }

        private async Task LoadEmployees()
        {
            try
            {
                var list = await _service.GetAllAsync();
                Employees = new ObservableCollection<Employee>(list);
                Status = $"Записей: {list.Count}";
            }
            catch (Exception ex)
            {
                Status = $"Ошибка загрузки: {ex.Message}";
            }
        }

        public async Task RefreshAsync() => await LoadEmployees();

        public async Task AddEmployee(Employee e)
        {
            await _service.AddAsync(e);
            await LoadEmployees();
        }

        public async Task UpdateEmployee(Employee e)
        {
            await _service.UpdateAsync(e);
            await LoadEmployees();
        }

        public async Task DeleteEmployee(Employee e)
        {
            await _service.DeleteAsync(e);
            await LoadEmployees();
        }
    }
}
