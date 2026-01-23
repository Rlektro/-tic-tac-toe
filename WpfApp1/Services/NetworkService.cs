using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WpfApp1.DTOs;

namespace WpfApp1.Services
{
    internal class NetworkService : IDisposable
    {
        private TcpListener? _server;

        private TcpClient? _client;
        private NetworkStream? _clientStream;
        private StreamReader? _reader;
        private StreamWriter? _writer;

        private CancellationTokenSource? _listenerCts;
        private ConnectionRole _currentRole;
        private bool _isConnected;
        #region Props
        public bool IsConnected => _isConnected;
        public ConnectionRole CurrentRole => _currentRole;
        public event Action? OnConnected;
        public event Action? OnDisconnected;
        public event Action<string>? OnError;
        public event Action<string>? OnStatusChanged;
        #endregion

        public NetworkService()
        {
            _isConnected = false;
        }
        public async Task StartAsHostAsync(int port)
        {
            try
            {
                _currentRole = ConnectionRole.Host;
                _server = new TcpListener(IPAddress.Any, port);
                _server.Start();
                OnStatusChanged?.Invoke($"Ожидаем подключения на порту {port}...");
                _listenerCts = new CancellationTokenSource();
                _ = Task.Run(() => AcceptConnectionsAsync(_listenerCts.Token));
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Ошибка запуска сервера: {ex.Message}");
            }
        }
        private async Task AcceptConnectionsAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var client = await _server!.AcceptTcpClientAsync(cancellationToken);
                    if (_isConnected)
                    {
                        client.Close();
                        continue;
                    }
                    OnStatusChanged?.Invoke("Игрок подключился!");
                    _client = client;
                    _clientStream = client.GetStream();
                    _reader = new StreamReader(_clientStream, Encoding.UTF8);
                    _writer = new StreamWriter(_clientStream, Encoding.UTF8)
                    {
                        AutoFlush = true
                    };

                    _isConnected = true;

                    // Останавливаем прослушивание новых подключений
                    _listenerCts?.Cancel();
                    _server?.Stop();
                    OnConnected?.Invoke();
                    OnStatusChanged?.Invoke("Игрок подключен!");
                }
                catch(Exception ex)
                {
                    OnError?.Invoke($"Ошибка принятия подключения: {ex.Message}");
                }
            }
        }
        public async Task ConnectAsClientAsync(string ip, int port)
        {
            try
            {
                _currentRole = ConnectionRole.Client;

                OnStatusChanged?.Invoke($"Подключаемся к {ip}:{port}...");

                _client = new TcpClient();
                await _client.ConnectAsync(ip, port);

                _clientStream = _client.GetStream();
                _reader = new StreamReader(_clientStream, Encoding.UTF8);
                _writer = new StreamWriter(_clientStream, Encoding.UTF8)
                {
                    AutoFlush = true
                };

                _isConnected = true;

                OnConnected?.Invoke();
                OnStatusChanged?.Invoke($"Подключено к {ip}:{port}");
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Ошибка подключения: {ex.Message}");
            }
        }
        public async Task SendMessageAsync(GameMessage message)
        {
            if (!_isConnected) return;
            try
            {
                string json = JsonSerializer.Serialize(message);
                _writer?.WriteLineAsync(json);
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Ошибка отправки: {ex.Message}");
                Disconnect();
            }
        }
        public void Disconnect()
        {
            if (!_isConnected) return;

            _isConnected = false;

            // Отправляем сообщение об отключении
            if (_client?.Connected == true)
            {
                try
                {
                    var disconnectMsg = new GameMessage
                    {
                        Type = MessageType.Disconnect,
                    };
                    string json = JsonSerializer.Serialize(disconnectMsg);
                    _writer?.WriteLineAsync(json);
                }
                catch { }
            }

            _listenerCts?.Cancel();
            _reader?.Close();
            _writer?.Close();
            _clientStream?.Close();
            _client?.Close();
            _server?.Stop();

            OnDisconnected?.Invoke();
            OnStatusChanged?.Invoke("Отключено");
        }
        public void Dispose()
        {
            Disconnect();
            _listenerCts?.Dispose();
        }
    }
}
