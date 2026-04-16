using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.DTOs;

namespace WpfApp1.Exceptions
{
    internal class WrongTurnException : Exception
    {
        public GameSymbol ExpectedSymbol { get; }
        public GameSymbol AttemptedSymbol { get; }

        public WrongTurnException(GameSymbol expected, GameSymbol attempted)
            : base($"Ожидался ход игрока '{expected}', но пытается ходить игрок '{attempted}'")
        {
            ExpectedSymbol = expected;
            AttemptedSymbol = attempted;
        }
    }
}
