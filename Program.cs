using Avalonia;
using Avalonia.ReactiveUI;
using Microsoft.EntityFrameworkCore;
using proekt;
using proekt.Models;
using proekt.Services;
using proekt.ViewModels;
using System;

class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace()
            .UseReactiveUI();

    public static EmployeeViewModel CreateEmployeeViewModel()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=79.174.88.58;Port=16639;Database=Sozarukov;Username=Sozarukov;Password=Sozarukov123.")
            .Options;

        var context = new AppDbContext(options);
        var service = new EmployeeService(context);
        return new EmployeeViewModel(service);
    }
}
