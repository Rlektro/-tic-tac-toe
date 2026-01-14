using ControlzEx.Standard;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using WpfApp1.Helpers;
using WpfApp1.Models;
using WpfApp1.Stores;

namespace WpfApp1.Views
{
    internal class GameViewModel : ViewModelBase
    {
        #region Props

        private readonly GameStore _gameStore;
        private readonly BindableTwoDArray<string> _board;

        public BindableTwoDArray<string> Board => _board;
        #endregion Props

        public GameViewModel(GameStore gameStore)
        {
            _gameStore = gameStore;
            _board = _gameStore.Board;
        }
        #region Commands
        private RelayCommand? selectSpace;

        public RelayCommand SelectSpace
        {
            get
            {
                return selectSpace ??
                    (selectSpace = new RelayCommand(async obj =>
                    {
                        string? index = obj as string;
                        if(index != null)
                        {
                            SelectedSpace selectedSpace = new SelectedSpace()
                            {
                                Index = index,
                                Symbol = "O",
                            };
                            await _gameStore.SelectSpace(selectedSpace);
                        }
                    })); 
            }
        }
        #endregion Commands
    }
}
