namespace OnlineShopWebApp.Models
{
    public class Cart
    {
        public Guid Id { get; set; }
        public User User { get; set; }
        public List<CartItem> Items { get; set; }
        public decimal? TotalCost => Items?.Sum(item => item.Cost);
        
    }       
    
}
