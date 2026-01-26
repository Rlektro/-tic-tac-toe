using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using WpfApp1.DTOs;
using WpfApp1.Services.Notification;

namespace WpfApp1.Services
{
    internal class NetworkService : IDisposable
    {
        INotificationService _notificationService;

        private TcpListener? _server;

        private TcpClient? _client;
        private NetworkStream? _clientStream;
        private StreamReader? _reader;
        private StreamWriter? _writer;

        private CancellationTokenSource? _listenerCts;
        private CancellationTokenSource? _accepterCts;
        private Task? _listeningTask;
        private ConnectionRole? _currentRole;
        #region Props
        public bool IsConnected => _client?.Connected == true? true:false;
        public ConnectionRole? CurrentRole => _currentRole;
        public event Action? OnConnected;
        public event Action? OnDisconnected;
        public event Action<MoveData>? OnMoveDataReceived;
        #endregion

        public NetworkService(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }
        public async Task StartAsHostAsync(int port,CancellationToken ct)
        {
            if (ct.IsCancellationRequested) ct.ThrowIfCancellationRequested();
            try
            {
                _currentRole = ConnectionRole.Host;
                _server = new TcpListener(IPAddress.Any, port);
                _server.Start();
                _accepterCts = new CancellationTokenSource();
                await AcceptConnectionsAsync(_accepterCts.Token, ct);
            }
            catch (OperationCanceledException)
            {
                Dispose();
                throw new OperationCanceledException();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка запуска сервера: {ex.Message}");
            }
        }
        private async Task AcceptConnectionsAsync(CancellationToken _accepterCt, CancellationToken ct)
        {
            while (!_accepterCt.IsCancellationRequested)
            {
                if (ct.IsCancellationRequested)
                    ct.ThrowIfCancellationRequested();
                try
                {
                    var client = await _server!.AcceptTcpClientAsync(ct);
                    if (IsConnected)
                    {
                        client.Close();
                        continue;
                    }
                    _client = client;
                    _clientStream = client.GetStream();
                    _reader = new StreamReader(_clientStream, Encoding.UTF8);
                    _writer = new StreamWriter(_clientStream, Encoding.UTF8)
                    {
                        AutoFlush = true
                    };

                    // Останавливаем прослушивание новых подключений
                    _accepterCts?.Cancel();
                    _server?.Stop();
                    await StartListeningAsync(ct);
                    OnConnected?.Invoke();
                }
                catch (OperationCanceledException)
                {
                    throw new OperationCanceledException();
                }
                catch(Exception ex)
                {
                    throw new Exception($"Ошибка принятия подключения: {ex.Message}");
                }
            }
        }
        public async Task ConnectAsClientAsync(string ip, int port,CancellationToken ct)
        {
            try
            {
                if (ct.IsCancellationRequested) ct.ThrowIfCancellationRequested();
                _currentRole = ConnectionRole.Client;

                _client = new TcpClient();
                await _client.ConnectAsync(ip, port,ct);

                _clientStream = _client.GetStream();
                _reader = new StreamReader(_clientStream, Encoding.UTF8);
                _writer = new StreamWriter(_clientStream, Encoding.UTF8)
                {
                    AutoFlush = true
                };

                await StartListeningAsync(ct);
                OnConnected?.Invoke();
            }
            catch (OperationCanceledException)
            {
                throw new OperationCanceledException();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка подключения: {ex.Message}");
            }
        }
        public async Task StartListeningAsync(CancellationToken ct)
        {
            if (ct.IsCancellationRequested) ct.ThrowIfCancellationRequested();
            //if (!_isConnected || _clientStream == null)
            //    return;

            // Отменяем предыдущую задачу прослушивания, если она есть
            _listenerCts?.Cancel();
            if (_listeningTask != null && !_listeningTask.IsCompleted)
            {
                try
                {
                    await _listeningTask;
                }
                catch (OperationCanceledException) { }
                catch (Exception) { }
            }

            _listenerCts = new CancellationTokenSource();
            _listeningTask = Task.Run(() => ListenMessagesAsync(_listenerCts.Token), _listenerCts.Token);
        }
        private async Task ListenMessagesAsync(CancellationToken ct)
        {
            if (_reader == null) return;

            try
            {
                while (!ct.IsCancellationRequested && IsConnected )
                {
                    try
                    {
                        // Используем ReadLineAsync для чтения строковых сообщений
                        var json = await _reader.ReadLineAsync().WaitAsync(ct);

                        if (string.IsNullOrEmpty(json))
                        {
                            // Пустое сообщение может означать разрыв соединения
                            if (!IsConnected)
                            {
                                await DisconnectAsync();
                                break;
                            }
                            continue;
                        }

                        try
                        {
                            var message = JsonSerializer.Deserialize<GameMessage>(json);
                            if (message != null)
                            {
                                // Обрабатываем сообщение о дисконнекте
                                if (message.Type == MessageType.Disconnect)
                                {
                                    await DisconnectAsync();
                                    break;
                                }
                                else if (message.Type == MessageType.MakeMove)
                                {
                                    if (message.Data is JsonElement jsonElement)
                                    {
                                        var moveData = jsonElement.Deserialize<MoveData>();
                                        if (moveData != null)
                                        {
                                            OnMoveDataReceived?.Invoke(moveData);
                                        }
                                    }
                                }
                            }
                        }
                        catch (JsonException ex)
                        {
                            _notificationService.OnError($"Ошибка десериализации: {ex.Message}");
                            continue;
                        }
                    }
                    catch (IOException ex)
                    {
                        // Ошибка ввода-вывода - разрыв соединения
                        _notificationService.OnError($"Ошибка соединения: {ex.Message}");
                        break;
                    }
                    catch (OperationCanceledException)
                    {
                        // Запрос на отмену
                        break;
                    }
                    catch (Exception ex)
                    {
                        _notificationService.OnError($"Ошибка чтения: {ex.Message}");
                        // Не разрываем соединение при других ошибках
                        await Task.Delay(1000, ct);
                    }
                }
            }
            catch (Exception ex)
            {
                _notificationService.OnError($"Остановлено слушание: {ex.Message}");
            }
            finally
            {
                await DisconnectAsync();
            }
        }
        public async Task SendMessageAsync(GameMessage message)
        {
            if (!IsConnected || _writer == null) return;
            try
            {
                
                string json = JsonSerializer.Serialize(message);
                await _writer.WriteLineAsync(json);
                await _writer.FlushAsync();
            }
            catch (Exception ex)
            {
                await DisconnectAsync();
                throw new Exception($"Ошибка отправки: {ex.Message}");
            }
        }
        public async Task DisconnectAsync()
        {
            // Отправляем сообщение об отключении
            if (IsConnected)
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
            if (_listeningTask != null && !_listeningTask.IsCompleted)
            {
                try
                {
                    await _listeningTask.WaitAsync(TimeSpan.FromSeconds(2));
                }
                catch { }
            }
            _accepterCts?.Cancel();
            _reader?.Close();
            _writer?.Close();
            _clientStream?.Close();
            _client?.Close();
            _server?.Stop();
            OnDisconnected?.Invoke();
        }

        public void Dispose()
        {
            _ = DisconnectAsync();
            _reader?.Dispose();
            _writer?.Dispose();
            _clientStream?.Dispose();
            _client?.Dispose();
            _server?.Dispose();
            _listenerCts?.Dispose();
            _accepterCts?.Dispose();
        }
    }
}
