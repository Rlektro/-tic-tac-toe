using System.Text.Json.Serialization;

namespace WpfApp1.DTOs
{
    public enum MessageType
    {
        MakeMove,       // Ход
        GameState,      // Обновление состояния
        Disconnect,     // Отключение
        Error           // Ошибка
    }
    public enum GameStatus
    {
        NotStarted,
        InProgress,
        Finished,
    }
    public class GameMessage
    {
        [JsonPropertyName("type")]
        public MessageType Type { get; set; }

        [JsonPropertyName("data")]
        public object? Data { get; set; }
    }
    public record GameResultData
    {
        public GameSymbol? Winner { get; set; }
        public bool IsDraw { get; init; }
        public bool IsAnotherEnd { get; init; }
        public string? Text { get; init; }
        
    }
    public record MoveData
    {
        public required int Row { get; set; }
        public required int Column { get; set; }
        public required GameSymbol Symbol { get; init; }
    }
    public enum ConnectionRole
    {
        Host,   // Создатель игры (слушает подключения)
        Client, // Присоединяющийся игрок
    }
    public enum GameSymbol
    {
        Empty,
        X,
        O,
    }
    public enum GameMode
    {
        Local,
        NetworkHost,
        NetworkClient,
    }

}
