using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Services
{
    class TcpHelper
    {
        /// <summary>
        /// Проверяет, является ли значение валидным TCP/UDP портом
        /// </summary>
        /// <param name="port">Порт для проверки</param>
        /// <returns>true, если порт валиден (1-65535), иначе false</returns>
        public static bool IsValidPort(int port)
        {
            return port >= 1 && port <= 65535;
        }
    }
}
