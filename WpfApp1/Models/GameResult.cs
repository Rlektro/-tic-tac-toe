namespace WpfApp1.Models
{
    internal record GameResult
    {
        public string? Winner { get; set; }
        public bool IsDraw { get; init; }
    }
    internal record SelectedSpace
    {
        public required string Index { get; set; }
        public required string Symbol { get; init; }
    }

}
