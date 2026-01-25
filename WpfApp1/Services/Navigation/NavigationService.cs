using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Stores;
using WpfApp1.ViewModels;

namespace WpfApp1.Services.Navigation
{
    internal class NavigationService<TViewModel> : INavigationService<TViewModel> where TViewModel : ViewModelBase
    {
        private readonly NavigationStore _navigationStore;
        private readonly Func<TViewModel> _createViewModel;

        public NavigationService(NavigationStore navigationStore, Func< TViewModel> createViewModel)
        {
            _navigationStore = navigationStore;
            _createViewModel = createViewModel;
        }

        public void Navigate()
        {
            _navigationStore.CurrentDialogViewModel = _createViewModel();
            _navigationStore.IsOpenDialog = true;
        }
        public void CloseDialog()
        {
            _navigationStore.IsOpenDialog = false;
            _navigationStore.CurrentDialogViewModel = null;
        }
    }
}
