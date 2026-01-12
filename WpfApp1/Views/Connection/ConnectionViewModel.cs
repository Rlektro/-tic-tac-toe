using ControlzEx.Standard;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Views
{
    internal class ConnectionViewModel : ViewModelBase
    {
        #region Props
        
        private bool isEnabled;
		public bool IsEnabled
		{
			get
			{
				return isEnabled;
			}
			set
			{
				isEnabled = value;
				OnPropertyChanged(nameof(IsEnabled));
			}
		}

		private int inPort;
		public int InPort
		{
			get
			{
				return inPort;
			}
			set
			{
				inPort = value;
				OnPropertyChanged(nameof(InPort));
			}
		}

		private int outPort;
		public int OutPort
		{
			get
			{
				return outPort;
			}
			set
			{
				outPort = value;
				OnPropertyChanged(nameof(OutPort));
			}
		}
		private string address;
		public string Address
		{
			get
			{
				return address;
			}
			set
			{
				address = value;
				OnPropertyChanged(nameof(Address));
			}
		}
        #endregion Props

        /* TODO: private RelayCommand? connectCommand;

		public RelayCommand ConnectCommand
		{
			get
			{
				return connectCommand ??
					(connectCommand = new RelayCommand(obj =>
					{
					}));
			}
		}*/
        public ConnectionViewModel()
        {
            isEnabled = true;
            inPort = 49152;
            address = "";
            outPort = 49152;
        }
    }
}
