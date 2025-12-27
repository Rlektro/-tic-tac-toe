using ControlzEx.Standard;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp1.Views.Home
{
    internal class AppViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
        private bool myTurn;
        public bool MyTurn
        {
            get { return myTurn; }
            set { myTurn = value; OnPropertyChanged("TextCountWords");}
        }
        
        public AppViewModel()
        {
            
            myTurn = true;
        }

        private RelayCommand? selectSpace;

        public RelayCommand SelectSpace
        {
            get
            {
                return selectSpace ??
                    (selectSpace = new RelayCommand(obj =>
                    {
                        System.Windows.Controls.Label? label = obj as System.Windows.Controls.Label;
                        if (label != null)
                        {
                            label.Content = "X";
                        }
                    }));
            }
        }
    }
}
