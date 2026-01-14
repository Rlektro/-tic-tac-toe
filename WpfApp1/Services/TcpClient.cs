using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Helpers;

namespace WpfApp1.Services
{
    class TcpClient
    {
        private TcpClient tcpClient;
        public TcpClient() 
        {
            tcpClient = new TcpClient();
        }
        private int _port;
        public int Port
        {
            get { return _port; }
            set {
                if (TcpHelper.IsValidPort(value))
                _port = value;
            }
        }

        public async Task ConnectAsync(string host, int port)
        {
            await tcpClient.ConnectAsync(host, port);

        }
    }
}
