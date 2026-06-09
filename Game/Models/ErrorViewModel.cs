namespace Game.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
    public class GameItem  // ← must be GameItem, NOT Game
    {
        public int GameId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int StockCount { get; set; }
        public decimal Price { get; set; }
        public string CoverImageUrl { get; set; } = string.Empty;
    }
}
