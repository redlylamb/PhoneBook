using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PhoneBook.Models;
using PhoneBook.Services;
using PhoneBook.ViewModels;
using System.Windows;

namespace PhoneBook
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            var connectionString =
                @"Server=REDLYLAMB\REDLYLAMB;Database=lab;Trusted_Connection=True;TrustServerCertificate=True;";

            services.AddDbContext<LabContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddSingleton<IDialogService, DialogService>();

            services.AddTransient<MainViewModel>();

            services.AddSingleton<MainWindow>(sp =>
            {
                var window = new MainWindow();
                window.DataContext = sp.GetRequiredService<MainViewModel>();
                return window;
            });

            var serviceProvider = services.BuildServiceProvider();

            using (var scope = serviceProvider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<LabContext>();

                if (!db.Database.CanConnect())
                {
                    MessageBox.Show(
                        "Не удалось подключиться к базе данных.",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);

                    Shutdown();
                    return;
                }

                MessageBox.Show("Подключение к базе данных успешно!");
            }

            var mainWindow = serviceProvider.GetRequiredService<MainWindow>();

            mainWindow.Show();
        }
    }
}