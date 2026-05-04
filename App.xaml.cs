using Microsoft.Extensions.DependencyInjection;
using PhoneBook.Services;
using PhoneBook.ViewModels;
using System.Configuration;
using System.Data;
using System.Windows;

namespace PhoneBook
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            //коллекциz для регистрации сервисов
            var services = new ServiceCollection();

            //регистрация сервисов с указанием времени жизни (lifetime)
            //IDialogService как Singleton, потому что он не хранит состояние пользователя и должен быть единственным на всё приложение
            services.AddSingleton<IDialogService, DialogService>();

            //ViewModel как Transient, потому что в будущем при навигации будут нужны новые экземпляры (каждый раз новый объект)
            services.AddTransient<MainViewModel>();

            //главное окно как Singleton с явной установкой DataContext
            //лямбда-выражение sp получает провайдер сервисов и создаёт окно, внедряя в DataContext экземпляр MainViewModel из контейнера
            services.AddSingleton<MainWindow>(sp =>
            {
                var window = new MainWindow();
                window.DataContext = sp.GetRequiredService<MainViewModel>();
                return window;
            });

            //контейнер
            var serviceProvider = services.BuildServiceProvider();

            //главное окно через DI и показываем его
            var mainWindow = serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }

}
