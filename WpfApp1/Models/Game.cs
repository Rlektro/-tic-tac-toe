using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Helpers;

namespace WpfApp1.Models
{
    public class Game
    {
        public bool _isMyTurn;
        public BindableTwoDArray<string> _board;
        
        public event Action? GameEnded;
        public Game(bool isHost)
        {

            _board = new BindableTwoDArray<string>(3, 3);
            for (int i = 0; i < 3; i++)
            {
                for (int y = 0; y < 3; y++)
                {
                    _board[i, y] = "";
                }
            }
        }
        public bool SelectSpace(string index)
        {
            //TEST:

            //if (_isMyTurn) return false;
            if (_isMyTurn)
            {
                if (_board[index] == "")
                    _board[index] = "X";
            }
            else
            {
                if (_board[index] == "")
                    _board[index] = "O";
            }

            _isMyTurn = !_isMyTurn;
            if(CheckForWin(_board)|| CheckForDraw(_board))
            GameEnded?.Invoke();
            return true;
        }
        static bool CheckForWin(string[,] board)
        {
            return (board[0,0] == board[0,1] && board[0, 1] == board[0, 2]) ||
                (board[1,0] == board[1,1] && board[1,1] == board[1,2]) ||
                (board[2,0] == board[2,1] && board[2,1] == board[2, 2]) ||
                (board[0, 0] == board[1, 0] && board[1, 0] == board[2, 0]) ||
                (board[0, 1] == board[1, 1] && board[1, 1] == board[2, 1]) ||
                (board[0, 2] == board[1, 2] && board[1, 2] == board[2, 2]) ||
                (board[0, 0] == board[1, 1] && board[1, 1] == board[2, 2]) ||
                (board[0,2] == board[1,1] && board[1,1] == board[2,0]);
        }
        static bool CheckForDraw(string[,] board)
        {
            // Проверяем, остались ли свободные ячейки
            foreach (string cell in board)
            {
                if (cell != "X" && cell != "O")
                    return false;
            }
            return true;
        }
    }
}
