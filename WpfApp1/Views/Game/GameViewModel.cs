using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using WpfApp1.Helpers;
using WpfApp1.Models;

namespace WpfApp1.Views
{
    internal class GameViewModel : ViewModelBase
    {
        private readonly Game _game;

        public BindableTwoDArray<string> Board => _game._board;
        public GameViewModel()
        {

        }

    }
}
