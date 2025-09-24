using Avalonia.Controls;
using proekt.ViewModels;
using proekt.Services;
using proekt.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using proekt.Views;
using System;

namespace proekt
{
    public partial class MainWindow : Window
    {
        
        public MainWindow()
        {
            InitializeComponent();

            var vm = CreateViewModelWithFallback();
            DataContext = vm;
            _ = vm.RefreshAsync();

            
        }

        private EmployeeViewModel Vm => (EmployeeViewModel)DataContext!;

        private EmployeeViewModel CreateViewModelWithFallback()
        {
            // Try Postgres
            try
            {
                var pgOptions = new DbContextOptionsBuilder<AppDbContext>()
                    .UseNpgsql("Host=79.174.88.58;Port=16639;Database=Sozarukov;Username=Sozarukov;Password=Sozarukov123.;Ssl Mode=Require;Trust Server Certificate=true;Include Error Detail=true")
                    .Options;
                var pgContext = new AppDbContext(pgOptions);
                if (pgContext.Database.CanConnect())
                {
                    
                    var pgService = new EmployeeService(pgContext);
                    return new EmployeeViewModel(pgService);
                }
            }
            catch { }

            // Fallback to SQLite
            var sqliteOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite($"Data Source={AppContext.BaseDirectory}app.db")
                .Options;
            var sqliteContext = new AppDbContext(sqliteOptions);
            sqliteContext.Database.EnsureCreated();
            
            var sqliteService = new EmployeeService(sqliteContext);
            return new EmployeeViewModel(sqliteService);
        }


        private async void OnAddClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var dialog = new EmployeeEditDialog();
            var result = await dialog.ShowDialog<Employee?>(this);
            if (result != null)
            {
                await Vm.AddEmployee(result);
            }
        }

        private async void OnEditClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (Vm.SelectedEmployee == null)
                return; 

            var copy = new Employee
            {
                Id = Vm.SelectedEmployee.Id,
                FullName = Vm.SelectedEmployee.FullName,
                BirthDate = Vm.SelectedEmployee.BirthDate,
                HireDate = Vm.SelectedEmployee.HireDate,
                FireDate = Vm.SelectedEmployee.FireDate,
                DepartmentId = Vm.SelectedEmployee.DepartmentId,
                PositionId = Vm.SelectedEmployee.PositionId
            };

            var dialog = new EmployeeEditDialog(copy);
            var result = await dialog.ShowDialog<Employee?>(this);
            if (result != null)
            {
                await Vm.UpdateEmployee(result);
            }
        }

        private async void OnDeleteClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (Vm.SelectedEmployee == null)
                return;

            var box = new Window
            {
                Width = 300,
                Height = 150,
                Title = "Подтверждение удаления",
                Content = new StackPanel
                {
                    Margin = new Avalonia.Thickness(10),
                    Children =
                    {
                        new TextBlock { Text = "Удалить выбранного сотрудника?" },
                        new StackPanel
                        {
                            Orientation = Avalonia.Layout.Orientation.Horizontal,
                            Spacing = 10,
                            Children =
                            {
                                new Button { Content = "Да", Width = 80, Name = "YesBtn" },
                                new Button { Content = "Нет", Width = 80, Name = "NoBtn" }
                            }
                        }
                    }
                }
            };

            Button yes = ((StackPanel)((StackPanel)box.Content).Children[1]).Children[0] as Button;
            Button no = ((StackPanel)((StackPanel)box.Content).Children[1]).Children[1] as Button;

            TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
            yes.Click += (_, __) => { tcs.TrySetResult(true); box.Close(); };
            no.Click += (_, __) => { tcs.TrySetResult(false); box.Close(); };

            await box.ShowDialog(this);
            if (await tcs.Task)
            {
                await Vm.DeleteEmployee(Vm.SelectedEmployee);
            }
        }
    }
}
