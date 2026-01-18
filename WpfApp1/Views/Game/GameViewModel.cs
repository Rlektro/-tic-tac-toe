using CommunityToolkit.Mvvm.Input;
using ControlzEx.Standard;
using WpfApp1.DTOs;
using WpfApp1.Helpers;
using WpfApp1.Models;
using WpfApp1.Services;
using WpfApp1.Stores;

namespace WpfApp1.Views
{
    internal class GameViewModel : ViewModelBase
    {

        private readonly GameService _gameService;

        private readonly BindableTwoDArray<string>? _board;

        #region Props
        public BindableTwoDArray<string>? Board => _board;
        #endregion Props

        public GameViewModel(Game game,GameService gameService)
        {
            _gameService = gameService; 
        }
        private void StartGame()
        {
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
                    string? index = obj as string;
                    if (index != null)
                    {
                        int row;
                        int column;
                        _board.SplitIndex(index,out row, out column);
                        _gameStore.SelectSpace();
                        // TEST: _board[index] = "X";
                        //MoveData selectedSpace = new MoveData()
                        //{
                        //    Index = index,
                        //    Symbol = GameSymbol.X,
                        //};
                        //await _gameStore.SelectSpace(selectedSpace);
                    }
                },obj => true);
            }
        }
        #endregion Commands
    }
}
