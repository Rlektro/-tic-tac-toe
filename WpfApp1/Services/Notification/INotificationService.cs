using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1.Services.Notification
{
    internal interface INotificationService 
    {
        public event Action<string>? Error;
        public event Action<string>? Warning;
        public void OnError(string error);
        public void OnWarning(string warning);
    }
}
