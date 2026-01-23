using WpfApp1.DTOs;
using WpfApp1.Exceptions;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    internal class GameService
    {
        private readonly NetworkService _networkService;
        private GameSymbol _mySymbol;
        private GameSymbol _opponentSymbol;
        private GameSymbol _currentTurn;
        private GameMode _gameMode;
        private bool IsStarted;

        //public event Action<GameResultData>? OnGameEnded;
        public event Action? OnGameStarted;
        //public event Action<string>? OnStatusChanged;
        public event Action<string>? OnError;

        public GameService(NetworkService networkService)
        {
            _networkService = networkService;
            IsStarted = false;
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
            IsStarted = true;
            OnGameStarted?.Invoke();
        }
        public async Task SendMoveAsync(MoveData moveData)
        {
        }
        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
