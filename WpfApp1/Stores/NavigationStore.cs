using WpfApp1.ViewModels;

namespace WpfApp1.Stores
{
    internal class NavigationStore
    {
        private ViewModelBase? _currentDialogViewModel;
        public ViewModelBase? CurrentDialogViewModel
        {
            get { return _currentDialogViewModel; }
            set
            {
                //_currentDialogViewModel?.Dispose();
                _currentDialogViewModel = value;
                CurrentDialogViewModelChanged?.Invoke();

            }
        }
        private bool _isOpenDialog;
        public bool IsOpenDialog
        {
            get { return _isOpenDialog; }
            set
            {
                _isOpenDialog = value;
                IsOpenDialogChanged?.Invoke();

            }
        }
        public event Action? CurrentDialogViewModelChanged;
        public event Action? IsOpenDialogChanged;
    }
}
