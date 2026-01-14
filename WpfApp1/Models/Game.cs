using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Helpers;

namespace WpfApp1.Models
{
    internal class Game
    {
        private bool _isMyTurn;
        private  BindableTwoDArray<string> _board;
        private GameResult? _result;
        public event Action? GameEnded;

        public GameResult? Result => _result;
        public BindableTwoDArray<string> Board => _board;

        public Game(bool isHost)
        {
            _result = new GameResult();
            _board = new BindableTwoDArray<string>(3, 3);
            Clear();
        }
        
        public void Clear()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int y = 0; y < 3; y++)
                {
                    _board[i, y] = "";
                }
            }
        }
        public bool CheckWin()
        {
            string[,] board = _board;
            return (board[0, 0] == board[0, 1] && board[0, 1] == board[0, 2]) ||
                (board[1, 0] == board[1, 1] && board[1, 1] == board[1, 2]) ||
                (board[2, 0] == board[2, 1] && board[2, 1] == board[2, 2]) ||
                (board[0, 0] == board[1, 0] && board[1, 0] == board[2, 0]) ||
                (board[0, 1] == board[1, 1] && board[1, 1] == board[2, 1]) ||
                (board[0, 2] == board[1, 2] && board[1, 2] == board[2, 2]) ||
                (board[0, 0] == board[1, 1] && board[1, 1] == board[2, 2]) ||
                (board[0, 2] == board[1, 1] && board[1, 1] == board[2, 0]);
        }
        public bool CheckDraw()
        {
            string[,] board = _board;

            // Проверяем, остались ли свободные ячейки
            foreach (string cell in board)
            {
                if (cell != "X" && cell != "O")
                    return false;
            }
            return true;
        }
        public async Task SelectSpace(SelectedSpace selectedSpace)
        {
            //TEST:
            bool selectResult = false;
            //if (_isMyTurn) return false;
            if (_isMyTurn)
            {
                if (_board[selectedSpace.Index] == "")
                {
                    _board[selectedSpace.Index] = selectedSpace.Symbol;
                    selectResult = true;
                }
                selectResult = false;
            }
            else
            {
                if (_board[selectedSpace.Index] == "")
                {
                    _board[selectedSpace.Index] = selectedSpace.Symbol;
                    selectResult = true;
                }
                selectResult = false;
            }
            if (selectResult)
            {
                if (CheckWin())
                {
                    _result = new GameResult()
                    {
                        Winner = "",
                        IsDraw = false,
                    };
                    GameEnded?.Invoke();

                }
                if (CheckDraw())
                {
                    _result = new GameResult()
                    {
                        Winner = "",
                        IsDraw = true,
                    };
                    GameEnded?.Invoke();

                }
                _isMyTurn = !_isMyTurn;
            }
        }
    }
}
