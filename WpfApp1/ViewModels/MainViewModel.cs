using MaterialDesignThemes.Wpf;
using WpfApp1.Services.Notification;
using WpfApp1.Stores;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WpfApp1.ViewModels
{
    class MainViewModel : ViewModelBase
    {
        private bool isOpenDialog;
        public bool IsOpenDialog
        {
            get
            {
                return isOpenDialog;
            }
            set
            {
                isOpenDialog = value;
                OnPropertyChanged(nameof(IsOpenDialog));
            }
        }
        private SnackbarMessageQueue _messageQueue;
        public SnackbarMessageQueue MessageQueue
        {
            get
            {
                return _messageQueue;
            }
            set
            {
                _messageQueue = value;
                OnPropertyChanged(nameof(MessageQueue));
            }
        }
        private readonly NavigationStore _navigationStore;
        private readonly INotificationService _notificationService;


        public ViewModelBase? CurrentViewModel => _navigationStore.CurrentDialogViewModel;
        public GameViewModel? GameViewModel {  get; }
        public MainViewModel(NavigationStore navigationStore,INotificationService notificationService, GameViewModel gameViewModel)
        {
            _messageQueue = new SnackbarMessageQueue();
            GameViewModel = gameViewModel;
            _navigationStore = navigationStore;
            _notificationService = notificationService;
            _notificationService.Error += OnError;
            _notificationService.Warning += OnWarning;
            _navigationStore.CurrentDialogViewModelChanged += OnCurrentViewModelChanged;
            _navigationStore.IsOpenDialogChanged += OnIsOpenDialogChanged;
            IsOpenDialog = false;
        }
        private void OnError(string error)
        {
            MessageQueue.Enqueue(error);
            //TODO: Отображение ошибок 
        }
        private void OnWarning(string warning)
        {
            MessageQueue.Enqueue(warning);
            //TODO: Отображение предупреждений 
        }
        private void OnCurrentViewModelChanged()
        {
            OnPropertyChanged(nameof(CurrentViewModel));
        }
        private void OnIsOpenDialogChanged()
        {
            IsOpenDialog = _navigationStore.IsOpenDialog;
        }
    }
}
