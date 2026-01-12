using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WpfApp1.Helpers
{
    internal class RelayCommand : ICommand
    {
        private Action<object>? execute;
        private Func<object, bool>? canExecute; 

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public RelayCommand(Action<object>? execute, Func<object, bool>? canExecute = null)
        {
            this.execute = execute;
            this.canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            if (parameter!=null)
            {
                return this.canExecute == null || this.canExecute(parameter);
            }
            return true;
        }

        public void Execute(object? parameter)
        {   
            if (parameter!=null) 
            this.execute?.Invoke(parameter);
        }
    } 
}
