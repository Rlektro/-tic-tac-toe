using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ControlzEx.Standard;
using WpfApp1.DTOs;
using WpfApp1.Exceptions;
using WpfApp1.Helpers;
using WpfApp1.Models;
using WpfApp1.Services;
using WpfApp1.Stores;

namespace WpfApp1.ViewModels
{
    internal class GameViewModel : ViewModelBase
    {
        private readonly GameService _gameService;

        private readonly Game _game;
        private readonly BindableTwoDArray<string> _board;
        public event Action<string>? OnWorning;


        #region Props
        public BindableTwoDArray<string> Board => _board;
        #endregion Props

        public GameViewModel(Game game, GameService gameService)
        {
            _game = game;
            _gameService = gameService;
            //_board = _game.Board;
        }
        private void UpdateBoard()
        {

        }
        private void OnGameStarted()
        {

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
                            int row;
                            int column;
                            _board.SplitIndex(index, out row, out column);
                            // TEST: _board[index] = "X";
                            //MoveData selectedSpace = new MoveData()
                            //{
                            //    Index = index,
                            //    Symbol = GameSymbol.X,
                            //};
                            //await _gameStore.SelectSpace(selectedSpace);
                        }
                    }
                    catch (WrongTurnException)
                    {
                        OnWorning?.Invoke("Не твой ход");
                    }

                }, obj => _game.CurrentStatus == GameStatus.InProgress);
            }
        }
        #endregion Commands
    }
}
