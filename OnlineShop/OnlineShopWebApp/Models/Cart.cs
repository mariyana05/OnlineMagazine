namespace OnlineShopWebApp.Models
{
    public record Cart(Guid Id, string UserId, List<CartItem> Items)
    {
        public Cart(string userId, List<CartItem> items)
            : this(Guid.NewGuid(), userId, items) { }

        public decimal? BasketPrice => Items?.Sum(item => item.Cost);
    }
}
