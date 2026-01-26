using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Runtime.InteropServices.JavaScript;
using System.Windows;
using System.Windows.Navigation;
using WpfApp1.Models;
using WpfApp1.Services;
using WpfApp1.Services.Navigation;
using WpfApp1.Services.Notification;
using WpfApp1.Stores;
using WpfApp1.ViewModels;
using WpfApp1.Views;
namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;


        public App()
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
        }
        private void ConfigureServices(IServiceCollection services)
        {
            // 1. Регистрация сервисов
            services.AddSingleton<Game>();
            services.AddSingleton<NetworkService>();
            services.AddSingleton<GameService>();
            services.AddSingleton<NavigationStore>();
            services.AddSingleton<GameResultStore>();
            services.AddSingleton<INotificationService,NotificationService>();

            // 2. Регистрация ViewModels
            services.AddTransient<GameViewModel>();
            services.AddTransient<MenuViewModel>();
            services.AddTransient<ResultViewModel>();
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<LoadViewModel>();


            // 3. Регистрация фабрик 
            services.AddTransient<Func<MenuViewModel>>(sp =>
                () => sp.GetRequiredService<MenuViewModel>());

            services.AddTransient<Func<ResultViewModel>>(sp =>
                () => sp.GetRequiredService<ResultViewModel>());

            // 5. Типизированные сервисы навигации
            services.AddSingleton<INavigationService<MenuViewModel>>(sp =>
                new NavigationService<MenuViewModel>(
                    sp.GetRequiredService<NavigationStore>(),
                    sp.GetRequiredService<Func<MenuViewModel>>()
                )
            );

            services.AddTransient<INavigationService<ResultViewModel>>(sp =>
                new NavigationService<ResultViewModel>(
                    sp.GetRequiredService<NavigationStore>(),
                    sp.GetRequiredService<Func<ResultViewModel>>()
                )
            );
            services.AddSingleton(s => new MainWindow()
            {
                DataContext = s.GetRequiredService<MainViewModel>()
            });
        }
        protected override void OnStartup(StartupEventArgs e)
        {
            MainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            MainWindow.Show();
            INavigationService<MenuViewModel> navigationService = _serviceProvider.GetRequiredService<INavigationService<MenuViewModel>>();
            navigationService.Navigate();
            base.OnStartup(e);
        }
    }
}
