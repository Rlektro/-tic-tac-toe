using WpfApp1.Stores;

namespace WpfApp1.Views.Main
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
        public ViewModelBase CurrentViewModel => _navigationStore.CurrentViewModel;
        public GameViewModel? GameViewModel {  get; }
        public MainViewModel(NavigationStore navigationStore,GameViewModel gameViewModel)
        {
            GameViewModel = gameViewModel;
            _navigationStore = navigationStore;
            _navigationStore.CurrentViewModelChanged += OnCurrentViewModelChanged;
            
            (CurrentViewModel as MenuViewModel).OnCloseMenu += OnToggleDialog;
            IsOpenDialog = false;
        }
        private void OnToggleDialog()
        {
            IsOpenDialog = !IsOpenDialog;
        }
        private void OnError(string ex)
        {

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
