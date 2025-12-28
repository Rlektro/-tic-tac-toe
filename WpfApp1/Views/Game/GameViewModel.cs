using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using WpfApp1.Models;

namespace WpfApp1.Views.Game
{
    internal class GameViewModel : INotifyPropertyChanged
    {
        #region Binding
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }


        #endregion Binding

        private bool isMyTurn;
        public bool IsMyTurn
        {
            get { return isMyTurn; }
            set { isMyTurn = value; OnPropertyChanged("IsMyTurn"); }
        }
        private BindableTwoDArray<string> turns;
        public BindableTwoDArray<string> Turns
        {
            get { return turns; }
            set { turns = value; OnPropertyChanged("Turns"); }
        }
        public GameViewModel()
        {
            Turns = new BindableTwoDArray<string>(3,3) ;
            for (int i=0; i < 3; i++)
            {
                for (int y = 0; y < 3; y++)
                {
                    Turns[i, y] = "";
                }
            }
            IsMyTurn = true;
        }
        private RelayCommand? selectSpace;

        public RelayCommand SelectSpace
        {
            get
            {
                return selectSpace ??
                    (selectSpace = new RelayCommand(obj =>
                    {
                        string index = (string)obj;
                        Turns[index] = "X";
                        //System.Windows.Controls.Label? label = obj as System.Windows.Controls.Label;
                        //if (label != null)
                        //{
                        //    label.Content = "X";
                        //}
                    }));
            }
        }
    }
}
