using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PhoneBook.Models;
using PhoneBook.Services;
using PhoneBook.ViewModels;
using System;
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

            // ГЛАВНОЕ ИЗМЕНЕНИЕ ЛР14
            services.AddDbContextFactory<LabContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddSingleton<IDialogService, DialogService>();

            services.AddSingleton<INavigationService, NavigationService>();

            services.AddSingleton<MainWindowViewModel>();

            services.AddTransient<ContactsListViewModel>();
            services.AddTransient<ContactEditViewModel>();
            services.AddTransient<AboutViewModel>();

            services.AddSingleton<MainWindow>();

            var provider = services.BuildServiceProvider();

            var navigation =
                provider.GetRequiredService<INavigationService>();

            navigation.NavigateTo<ContactsListViewModel>();

            var window = provider.GetRequiredService<MainWindow>();

            window.DataContext =
                provider.GetRequiredService<MainWindowViewModel>();

            window.Show();
        }
    }
}