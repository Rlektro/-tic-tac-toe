using MahApps.Metro.Controls;
using System.Configuration;
using System.Data;
using System.Windows;
using WpfApp1.Models;
using WpfApp1.Stores;
using WpfApp1.Views;
using WpfApp1.Views.Home;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private readonly Game _game;
        private readonly GameStore _gameStore;
        private readonly NavigationStore _navigationStore;
        public App()
        {
            _navigationStore = new NavigationStore();
            _game = new Game(true);
            _gameStore = new GameStore(_game);
        }
        protected override void OnStartup(StartupEventArgs e)
        {
            _navigationStore.CurrentViewModel = new ConnectionViewModel();
            _navigationStore.GameViewModel = new GameViewModel(_gameStore);
            MainWindow = new MainWindow()
            {
                DataContext = new MainViewModel(_navigationStore)
            };
            MainWindow.Show();
            base.OnStartup(e);
        }
        
    }

}
