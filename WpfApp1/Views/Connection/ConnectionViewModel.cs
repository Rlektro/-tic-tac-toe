using WpfApp1.Helpers;

namespace WpfApp1.Views
{
    internal class ConnectionViewModel : ViewModelBase
    {
        #region Props

        private bool isProcessing;
        public bool IsProcessing
        {
            get
            {
                return isProcessing;
            }
            set
            {
                isProcessing = value;
                OnPropertyChanged(nameof(IsProcessing));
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

        public event Action? OnStart;

        public ConnectionViewModel()
        {
            isProcessing = false;
            inPort = 49152;
            address = "";
            outPort = 49152;
        }
        #region Commands
        private RelayCommand? connectCommand;

        public RelayCommand ConnectCommand
        {
            get
            {
                return connectCommand ??
                    (connectCommand = new RelayCommand(obj =>
                    {
                        IsProcessing = true;
                        InPort = 49159;
                        IsProcessing = false;

                    }, (obj) => TcpHelper.IsValidPort(InPort)));
            }
        }
        private RelayCommand? createCommand;

        public RelayCommand CreateCommand
        {
            get
            {
                return createCommand ??
                    (createCommand = new RelayCommand(obj =>
                    {
                        IsProcessing = true;
                        OutPort = 49159;
                        IsProcessing = false;

                    }, (obj) => TcpHelper.IsValidPort(OutPort) && TcpHelper.IsValidIPv4(Address)));
            }
        }
        private RelayCommand? startCommand;

        public RelayCommand StartCommand
        {
            get
            {
                return startCommand ??
                    (startCommand = new RelayCommand(obj =>
                    {
                        OnStart?.Invoke();
                    }));
            }
        }
        #endregion Commands
    }
}
