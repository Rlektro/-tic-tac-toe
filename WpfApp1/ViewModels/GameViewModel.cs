using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ControlzEx.Standard;
using WpfApp1.DTOs;
using WpfApp1.Exceptions;
using WpfApp1.Helpers;
using WpfApp1.Models;
using WpfApp1.Services;
using WpfApp1.Services.Notification;
using WpfApp1.Stores;

namespace WpfApp1.ViewModels
{
    internal class GameViewModel : ViewModelBase
    {
        private readonly GameService _gameService;
        private readonly INotificationService _notificationService;

        private BindableTwoDArray<string> _board;
        

        #region Props
        public BindableTwoDArray<string> Board => _board;
        #endregion Props

        public GameViewModel(GameService gameService, INotificationService notificationService)
        {
            _notificationService = notificationService;
            _gameService = gameService;
            _gameService.CurrentBoardChenged += UpdateBoard;
            _board = new BindableTwoDArray<string>(3,3);
        }
        private void UpdateBoard(GameSymbol[,] board)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    _board[i, j] = SymbolToSring(board[i, j]);
                }
            }
        }
        private string SymbolToSring(GameSymbol gameSymbol)
        {
            return gameSymbol switch
            {
                GameSymbol.X => "X",
                GameSymbol.O => "O",
                GameSymbol.Empty => "",
                _ => ""
            };
        }
        #region Commands
        public IAsyncRelayCommand SelectSpace
        {
            get
            {
                return new AsyncRelayCommand<object>(async (obj) =>
                {
                    try
                    {
                        string? index = obj as string;
                        if (index != null)
                        {
                            int row = index[0] - '0';
                            int column = index[2] - '0';
                            await _gameService.MakeMoveAsync(row,column);
                        }
                    }
                    catch (WrongTurnException)
                    {
                        _notificationService.OnWarning("Не твой ход!");
                    }
                    catch (Exception ex)
                    {
                        _notificationService.OnError(ex.Message);
                    }

                });
            }
        }
        #endregion Commands
    }
}
