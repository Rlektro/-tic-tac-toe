using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1.Services.Notification
{
    internal class NotificationService : INotificationService
    {
        public event Action<string>? Error;
        public event Action<string>? Warning;

        public void OnError(string error)
        {
            Error?.Invoke(error);
        }

        public void OnWarning(string warning)
        {
             Warning?.Invoke(warning);
        }
    }
}
