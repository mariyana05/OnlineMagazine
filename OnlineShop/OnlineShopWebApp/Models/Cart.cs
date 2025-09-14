namespace OnlineShopWebApp.Models
{
    public class Cart
    {
        public int Id { get; }
        public string UserId { get; }   
        public List<CartItem> Items { get; }
        public decimal? BasketPrice => Items?.Sum(item => item.Cost);
    }
}
