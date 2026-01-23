using CommunityToolkit.Mvvm.Input;
using WpfApp1.Helpers;
using WpfApp1.Services;
using WpfApp1.Services.Navigation;

namespace WpfApp1.ViewModels
{
    internal class MenuViewModel : ViewModelBase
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

        private readonly GameService _gameService;
        private readonly INavigationService<MenuViewModel> _navigationService;

        public MenuViewModel(INavigationService<MenuViewModel> navigationService, GameService gameService)
        {
            _navigationService = navigationService;
            _gameService = gameService;
            isProcessing = false;
            inPort = 49152;
            address = "";
            outPort = 49152;
        }

        #region Commands
        public IAsyncRelayCommand ConnectCommand
        {
            get
            {
                return new AsyncRelayCommand(async () =>
                {
                    IsProcessing = true;

                    await _gameService.JoinGameAsync(address, inPort);

                    IsProcessing = false;
                }, () => TcpHelper.IsValidPort(InPort));
            }
        }
        public IAsyncRelayCommand CreateCommand
        {
            get
            {
                return new AsyncRelayCommand(async () =>
                {
                    IsProcessing = true;
                    await _gameService.CreateGameAsync(outPort);

                    IsProcessing = false;
                }, () => TcpHelper.IsValidPort(OutPort) && TcpHelper.IsValidIPv4(Address));
            }
        }
        public IAsyncRelayCommand StartCommand
        {
            get
            {
                return new AsyncRelayCommand(async () =>
                {
                    await _gameService.StartLocalAsync();

                    _navigationService.CloseDialog();
                    //DrawerHost.OpenDrawerCommand.Execute(Dock.Top);
                });
            }
        }
        #endregion Commands
    }
}
