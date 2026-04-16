using WpfApp1.DTOs;
using WpfApp1.Exceptions;
using WpfApp1.Helpers;

namespace WpfApp1.Models
{
    internal class Game
    {
        private GameSymbol _currentTurn;
        private readonly GameSymbol[,] _board;
        private GameStatus _currentStatus;

        public GameSymbol CurrentTurn => _currentTurn;
        public GameSymbol[,] Board => _board;
        public GameStatus CurrentStatus => _currentStatus;

        public event Action<GameResultData>? GameEnded;

        public Game()
        {
            _board = new GameSymbol[3, 3];
            Clear();
        }
        public bool IsMoveValid(MoveData moveData)
        {
            if (_currentTurn == moveData.Symbol)
            {
                if (_board[moveData.Row, moveData.Column] == GameSymbol.Empty)
                {
                    return true;
                }
                return false;
            }
            else
            {
                throw new WrongTurnException(_currentTurn, moveData.Symbol);
            }
        }
        public async Task SelectSpace(MoveData moveData)
        {
            if (IsMoveValid(moveData))
            {
                _board[moveData.Row, moveData.Column] = moveData.Symbol;
                if (CheckWin()) return;
                if (CheckDraw()) return;
                _currentTurn = _currentTurn == GameSymbol.X ? GameSymbol.O : GameSymbol.X;
            }

        }
        public bool CheckWin()
        {
            GameSymbol[,] board = _board;
            // Проверка строк
            for (int i = 0; i < 3; i++)
            {
                if (board[i, 0] != GameSymbol.Empty &&
                    board[i, 0] == board[i, 1] && board[i, 1] == board[i, 2])
                {
                    _currentStatus = GameStatus.Finished;
                    GameEnded?.Invoke(new GameResultData()
                    {
                        Winner = board[i, 0],
                        IsDraw = false,
                        IsAnotherEnd = false,
                        Text = null,
                    });
                    return true;
                }
            }

            // Проверка столбцов
            for (int i = 0; i < 3; i++)
            {
                if (board[0, i] != GameSymbol.Empty &&
                    board[0, i] == board[1, i] && board[1, i] == board[2, i])
                {
                    _currentStatus = GameStatus.Finished;

                    GameEnded?.Invoke(new GameResultData()
                    {
                        Winner = board[0, i],
                        IsDraw = false,
                        IsAnotherEnd = false,
                        Text = null,
                    });
                    return true;
                }
            }

            // Проверка диагоналей
            if (board[0, 0] != GameSymbol.Empty &&
                board[0, 0] == board[1, 1] && board[1, 1] == board[2, 2])
            {
                _currentStatus = GameStatus.Finished;
                GameEnded?.Invoke(new GameResultData()
                {
                    Winner = board[0, 0],
                    IsDraw = false,
                    IsAnotherEnd = false,
                    Text = null,
                });
                return true;
            }

            if (board[0, 2] != GameSymbol.Empty &&
                board[0, 2] == board[1, 1] && board[1, 1] == board[2, 0])
            {
                _currentStatus = GameStatus.Finished;
                GameEnded?.Invoke(new GameResultData()
                {
                    Winner = board[0, 2],
                    IsDraw = false,
                    IsAnotherEnd = false,
                    Text = null,
                });
                return true;
            }

            return false;
            
        }
        public bool CheckDraw()
        {
            GameSymbol[,] board = _board;

            // Проверяем, остались ли свободные ячейки
            foreach (GameSymbol cell in board)
            {
                if (cell == GameSymbol.Empty)
                    return false;
            }
            GameResultData result = new GameResultData()
            {
                Winner = null,
                IsDraw = true,
                IsAnotherEnd = false,
                Text = null,
            };
            _currentStatus = GameStatus.Finished;
            GameEnded?.Invoke(result);
            return true;
        }
        public void Clear()
        {
            _currentStatus = GameStatus.NotStarted;
            _currentTurn = GameSymbol.X;
            for (int i = 0; i < 3; i++)
            {
                for (int y = 0; y < 3; y++)
                {
                    _board[i, y] = GameSymbol.Empty;
                }
            }
        }
    }
}
