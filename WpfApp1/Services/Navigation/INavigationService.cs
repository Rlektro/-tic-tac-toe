using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;
using WpfApp1.ViewModels;

namespace WpfApp1.Services.Navigation
{
    internal interface INavigationService<T> where T : ViewModelBase
    {
        void Navigate(); 
        void CloseDialog();

    }
}
