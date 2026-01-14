using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Views;

namespace WpfApp1.Stores
{
    internal class NavigationStore
    {
        private ViewModelBase? _currentViewModel;
        public ViewModelBase? CurrentViewModel
        { 
            get { return _currentViewModel; }
            set { _currentViewModel = value; } 
        }

        private GameViewModel? _gameViewModel;
        public GameViewModel? GameViewModel
        {
            get { return _gameViewModel; }
            set { _gameViewModel = value; }
        }
    }
}
