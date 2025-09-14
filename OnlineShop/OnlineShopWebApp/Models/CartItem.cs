namespace OnlineShopWebApp.Models
{
    public class CartItem
    {
        public Guid Id { get; }
        public Product Product { get; }        
        public int Quantity { get; }
        public decimal Cost => Product.Cost * Quantity;

    }
}