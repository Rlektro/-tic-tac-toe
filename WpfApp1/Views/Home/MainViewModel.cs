using WpfApp1.Stores;

namespace WpfApp1.Views.Home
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
                OnPropertyChanged(nameof(isOpenDialog));
            }
        }
        private NavigationStore _navigationStore;
        public ViewModelBase? CurrentViewModel => _navigationStore.CurrentViewModel;
        public ViewModelBase? GameViewModel => _navigationStore.GameViewModel;
        public MainViewModel(NavigationStore navigationStore)
        {
            _navigationStore = navigationStore;
            _navigationStore.CurrentViewModelChanged += OnCurrentViewModelChanged;
            _navigationStore.GameViewModelChanged += OnGameViewModelChanged;

            if (CurrentViewModel is ConnectionViewModel)
            {
                ((ConnectionViewModel)CurrentViewModel).OnStart += OnCloseDialog;
            }
            IsOpenDialog = false;
        }
        private void OnCloseDialog()
        {
            if (IsOpenDialog)
            {
                IsOpenDialog = !IsOpenDialog;
            }
        }
        private void OnCurrentViewModelChanged()
        {
            OnPropertyChanged(nameof(CurrentViewModel));
        }
        private void OnGameViewModelChanged()
        {
            OnPropertyChanged(nameof(GameViewModel));
        }
    }
}
