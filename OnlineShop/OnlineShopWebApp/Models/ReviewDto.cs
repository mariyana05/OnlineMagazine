namespace OnlineShopWebApp.Models
{
    public class ReviewDto
    {
        public int ProductId { get; set; }
        public int Rating { get; set; } // 1-5
        public string Text { get; set; } = string.Empty;        
    }
}
