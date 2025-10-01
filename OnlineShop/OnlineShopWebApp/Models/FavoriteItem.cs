namespace OnlineShopWebApp.Models
{
    public class FavoriteItem
    {
        public int UserId {  get; set; }
        public int ProductId { get; set; }
        public List<FavoriteItem> Items { get; set; }
    }
}
