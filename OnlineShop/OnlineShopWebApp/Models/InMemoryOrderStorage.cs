namespace OnlineShopWebApp.Models
{
    public interface IOrderStorage
    {
        Guid Id { get; set; }
        List<CartItem> Items { get; set; }
        string UserId { get; set; }
    }

    public class InMemoryOrderStorage : IOrderStorage
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public List<CartItem> Items { get; set; }
    }
}
