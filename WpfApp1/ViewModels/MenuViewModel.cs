using CommunityToolkit.Mvvm.Input;
using MaterialDesignThemes.Wpf;
using WpfApp1.Helpers;
using WpfApp1.Services;
using WpfApp1.Services.Navigation;
using WpfApp1.Services.Notification;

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
                ConnectCommand.NotifyCanExecuteChanged();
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
                ConnectCommand.NotifyCanExecuteChanged();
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
        private readonly INotificationService _notificationService;
        public event Action<string>? Error;
        public event Action<string>? Warning;

        public MenuViewModel(INavigationService<MenuViewModel> navigationService, INotificationService notificationService, GameService gameService)
        {
            _navigationService = navigationService;
            _notificationService = notificationService;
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
                return new AsyncRelayCommand<object>(async (obj) =>
                {
                    try
                    {
                        IsProcessing = true;
                        await _gameService.JoinGameAsync(address, inPort);
                        _navigationService.CloseDialog();
                    }
                    catch (Exception ex)
                    {
                        _notificationService.OnError(ex.Message);
                        IsProcessing = false;
                    }
                });
            }
        }
        public IAsyncRelayCommand CreateCommand
        {
            get
            {
                return new AsyncRelayCommand(async () =>
                {
                    try
                    {
                        IsProcessing = true;
                        await _gameService.CreateGameAsync(outPort);
                        _navigationService.CloseDialog();
                    }
                    catch (Exception ex)
                    {
                        _notificationService.OnError(ex.Message);
                        IsProcessing = false;
                    }

                });
            }
        }
        public IAsyncRelayCommand StartCommand
        {
            get
            {
                return new AsyncRelayCommand(async () =>
                {
                    try
                    {
                        IsProcessing = true;
                        await _gameService.StartLocalAsync();
                        _navigationService.CloseDialog();
                    }
                    catch(Exception ex)
                    {
                        _notificationService.OnError(ex.Message);
                        IsProcessing = false;
                    }
                });
            }
        }
        #endregion Commands
    }
}
