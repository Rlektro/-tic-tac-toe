using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;
using WpfApp1.DTOs;
using WpfApp1.Models;
using WpfApp1.Services.Navigation;

namespace WpfApp1.ViewModels
{
    internal class ResultViewModel  : ViewModelBase
    {
		private String? _winnerSymbol;
		public String? WinnerSymbol
		{
			get
			{
				return _winnerSymbol;
			}
			set
			{
				_winnerSymbol = value;
				OnPropertyChanged(nameof(WinnerSymbol));
			}
		}
		private bool _isDraw;
		public bool IsDraw
		{
			get
			{
				return _isDraw;
			}
			set
			{
				_isDraw = value;
				OnPropertyChanged(nameof(IsDraw));
			}
		}
		private GameResultStore _resultStore;
		private INavigationService<MenuViewModel> _navigationService;
        public ResultViewModel(INavigationService<MenuViewModel> navigationService, GameResultStore gameResultStore)
        {
			_navigationService = navigationService;
            _resultStore = gameResultStore;
			_resultStore.OnCurrentResultChanged += UpdateCurrentGameResult;
        }
        private void UpdateCurrentGameResult()
        {
			WinnerSymbol = _resultStore.CurrentGameResult!.Winner switch 
			{ 
				GameSymbol.X => "X",
				GameSymbol.O => "O",
				_ =>" "
			};
            IsDraw = _resultStore.CurrentGameResult!.IsDraw;
        }
         public IAsyncRelayCommand ReturnToMenu
		{
			get
			{
				return new AsyncRelayCommand(async () =>
				{
					_navigationService.Navigate();
				});
			}
		}
		


    }
}
