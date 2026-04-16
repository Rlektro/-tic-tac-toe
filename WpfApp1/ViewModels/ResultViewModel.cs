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
		private string? _text;
		public string? Text
		{
			get
			{
				return _text;
			}
			set
			{
				_text = value;
				OnPropertyChanged(nameof(Text));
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
			if (_resultStore.CurrentGameResult != null) {
				if (_resultStore.CurrentGameResult.IsDraw)
				{
					Text = "Игра закончилась ничьей";
					return;
                }
				else if (_resultStore.CurrentGameResult.IsAnotherEnd)
				{
                    Text = _resultStore.CurrentGameResult.Text;
                    return;
                }
				else
				{
					Text = "Игру выиграли: ";
					Text += _resultStore.CurrentGameResult.Winner switch
                    {
                        GameSymbol.X => "X",
                        GameSymbol.O => "O",
                        _ => " "
                    };
                }
			}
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
