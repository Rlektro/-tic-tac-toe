using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Helpers;
using WpfApp1.Models;
using WpfApp1.Views;

namespace WpfApp1.Stores
{
    internal class GameStore
    {
        private readonly Game _game;

        private readonly BindableTwoDArray<string> _board;
        public BindableTwoDArray<string> Board => _board;

        public event Action<SelectedSpace>? SelectedSpace;

        public GameStore(Game game) 
        {
            _game = game;
            _board = game.Board;
        }

        public async Task SelectSpace(SelectedSpace selectedSpace)
        {

            await _game.SelectSpace(selectedSpace);

            // «аписываем в доску непустое значение (не null)
            Board[selectedSpace.Index] = selectedSpace.Symbol;

            SelectedSpace?.Invoke(selectedSpace);
        }
    }
}
