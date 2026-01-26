using CommunityToolkit.Mvvm.Input;
using ControlzEx.Standard;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    internal class LoadViewModel : ViewModelBase
    {
		private string _text;
		public string Text
		{
			get
			{
				return _text;
			}
			set
			{
				_text = value;
				OnPropertyChanged(nameof(Text));
			}
		}
        public event Action? Canceled;
        public LoadViewModel()
		{
			_text = "";
		}
		public IAsyncRelayCommand Cancel
        {
            get
            {
                return new AsyncRelayCommand<object>(async (obj) =>
                {
					Canceled?.Invoke();
                });
            }
        }
    }
}
