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
            set 
            {
                //_currentViewModel?.Dispose();
                _currentViewModel = value;
                OnCurrentViewModelChanged();
            }
        }

        private GameViewModel? _gameViewModel;
        public GameViewModel? GameViewModel
        {
            get { return _gameViewModel; }
            set 
            {
                _gameViewModel = value;
                OnGameViewModelChanged();
            }
        }

        public event Action? CurrentViewModelChanged;
        public event Action? GameViewModelChanged;


        private void OnCurrentViewModelChanged()
        {
            CurrentViewModelChanged?.Invoke();
        }
        private void OnGameViewModelChanged()
        {
            GameViewModelChanged?.Invoke();
        }
    }
}
