using WpfApp1.DTOs;
using WpfApp1.Exceptions;
using WpfApp1.Helpers;
using WpfApp1.Models;
using WpfApp1.Services.Navigation;
using WpfApp1.ViewModels;

namespace WpfApp1.Services
{
    internal class GameService : IDisposable
    {
        private readonly Game _game;
        private readonly NetworkService _networkService;
        private readonly INavigationService<ResultViewModel> _navigationService;
        private readonly GameResultStore _gameResultStore;
        private GameSymbol? _mySymbol;
        private GameSymbol? _opponentSymbol;
        private GameMode? _gameMode;

        public event Action<GameSymbol[,]>? CurrentBoardChenged;


        public GameService(Game game,GameResultStore gameResultStore,NetworkService networkService,INavigationService<ResultViewModel> navigationService)
        {
            _game = game;
            _game.GameEnded += OnGameEnded;
            _gameResultStore = gameResultStore;
            _networkService = networkService;
            _networkService.OnMoveDataReceived += async(moveData) => await GetMoveAsync(moveData);
            _networkService.OnDisconnected += Disconect;
            _navigationService = navigationService;
            //_networkService.OnError += (error) => OnError?.Invoke(error);
        }
        public async Task CreateGameAsync(int port, CancellationToken ct)
        {
            if (ct.IsCancellationRequested) ct.ThrowIfCancellationRequested();
            await _networkService.StartAsHostAsync(port, ct);
            _gameMode = GameMode.NetworkHost;
            _mySymbol = GameSymbol.X;
            _opponentSymbol = GameSymbol.O;
            Start();

        }
        public async Task JoinGameAsync(string ip, int port, CancellationToken ct)
        {
            if (ct.IsCancellationRequested) ct.ThrowIfCancellationRequested();
            await _networkService.ConnectAsClientAsync(ip, port, ct);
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
            //TODO: Сразу отправлять в CurrentGameResult текст результата 
            _navigationService.Navigate();
            _gameResultStore.CurrentGameResult = gameResult;
            _= _networkService.DisconnectAsync();
        }
        public GameSymbol[,] GetBoard()
        {
            return _game.Board;
        }
        private async Task GetMoveAsync(MoveData moveData)
        {
            await _game.SelectSpace(moveData);
            CurrentBoardChenged?.Invoke(_game.Board);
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
                GameSymbol mySymbol = (GameSymbol)_mySymbol!;
                var moveData = new MoveData
                {
                    Column = column,
                    Row = row,
                    Symbol = mySymbol,
                };
                if (!_game.IsMoveValid(moveData)) return;
                await _networkService.SendMessageAsync(new GameMessage
                {
                    Data = moveData,
                    Type = MessageType.MakeMove,
                });
                await _game.SelectSpace(moveData);
            }
            CurrentBoardChenged?.Invoke(_game.Board);
        }
        private void Disconect()
        {
            if( _game.CurrentStatus != GameStatus.Finished)
            {
                GameResultData gameResult = new GameResultData()
                {
                    Winner = null,
                    IsDraw = false,
                    IsAnotherEnd = true,
                    Text = "Принудительное отключение",
                };
                _navigationService.Navigate();
                _gameResultStore.CurrentGameResult = gameResult;
            }
             _mySymbol = null;
             _opponentSymbol = null;
             _gameMode = null;
        }
        public void Dispose()
        {
            Disconect();
            if (_game != null)
                _game.GameEnded -= OnGameEnded;

            if (_networkService != null)
            {
                _networkService.OnMoveDataReceived -= async (moveData) => await GetMoveAsync(moveData);
                _networkService.OnDisconnected -= Disconect;
            }
        }
    }
}
