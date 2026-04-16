using WpfApp1.Stores;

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
                OnPropertyChanged(nameof(isOpenDialog));
            }
        }
        private NavigationStore _navigationStore;
        public ViewModelBase? CurrentViewModel => _navigationStore.CurrentDialogViewModel;
        public GameViewModel? GameViewModel {  get; }
        public MainViewModel(NavigationStore navigationStore,GameViewModel gameViewModel)
        {
            GameViewModel = gameViewModel;
            _navigationStore = navigationStore;
            _navigationStore.CurrentDialogViewModelChanged += OnCurrentViewModelChanged;
            _navigationStore.IsOpenDialogChanged += OnIsOpenDialogChanged;
            IsOpenDialog = false;
        }
        private void OnError(string ex)
        {
            //TODO: Отображение ошибок 
        }
        private void OnWorning(string ex)
        {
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
