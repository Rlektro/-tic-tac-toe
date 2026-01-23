using WpfApp1.DTOs;
using WpfApp1.Exceptions;
using WpfApp1.Helpers;
using WpfApp1.Models;
using WpfApp1.Services.Navigation;
using WpfApp1.ViewModels;

namespace WpfApp1.Services
{
    internal class GameService
    {
        private readonly Game _game;
        private readonly NetworkService _networkService;
        private readonly INavigationService<ResultViewModel> _navigationService;
        private readonly GameResultStore _gameResultStore;
        private GameSymbol _mySymbol;
        private GameSymbol _opponentSymbol;
        private GameMode _gameMode;

        public event Action<GameSymbol[,]>? CurrentBoardChenged;
        public event Action? GameStarted;
        //public event Action<string>? OnStatusChanged;
        public event Action<string>? Error;

        public GameService(Game game,GameResultStore gameResultStore,NetworkService networkService,INavigationService<ResultViewModel> navigationService)
        {
            _game = game;
            _game.GameEnded += OnGameEnded;
            _gameResultStore = gameResultStore;
            _networkService = networkService;
            _navigationService = navigationService;
            //_networkService.OnError += (error) => OnError?.Invoke(error);
            //_networkService.OnStatusChanged += (text) => OnStatusChanged?.Invoke(text);
        }
        public async Task CreateGameAsync(int port)
        {
            await _networkService.StartAsHostAsync(port);
            _gameMode = GameMode.NetworkHost;
            _mySymbol = GameSymbol.X;
            _opponentSymbol = GameSymbol.O;
            Start();

        }
        public async Task JoinGameAsync(string ip, int port)
        {
            await _networkService.ConnectAsClientAsync(ip, port);
            _gameMode = GameMode.NetworkClient;
            _mySymbol = GameSymbol.O;
            _opponentSymbol = GameSymbol.X;
            Start();

        }
        public async Task StartLocalAsync()
        {
            _gameMode = GameMode.Local;
            Start();
        }
        private void Start()
        {
            _game.Clear();
            CurrentBoardChenged?.Invoke(_game.Board);
        }
        private void OnGameEnded(GameResultData gameResult)
        {
            _navigationService.Navigate();
            _gameResultStore.CurrentGameResult = gameResult;
        }
        public GameSymbol[,] GetBoard()
        {
            return _game.Board;
        }
        public async Task MakeMoveAsync(int row,int column)
        {
            if(_gameMode == GameMode.Local)
            {
                await _game.SelectSpace(new MoveData
                {
                    Column = column,
                    Row = row,
                    Symbol = _game.CurrentTurn,
                });
            }
            else
            {
                var moveData = new MoveData
                {
                    Column = column,
                    Row = row,
                    Symbol = _mySymbol,
                };
                await _game.SelectSpace(moveData);
                _ = _networkService.SendMessageAsync( new GameMessage
                {
                    Data = moveData,
                    Type = MessageType.MakeMove,
                });
            }
            CurrentBoardChenged?.Invoke(_game.Board);
        }
        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
