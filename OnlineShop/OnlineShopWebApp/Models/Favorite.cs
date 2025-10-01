namespace OnlineShopWebApp.Models
{
    public class Favorite
    {
        public Guid Id { get; set; }
        public int UserId {  get; set; }
        public List<FavoriteItem> Items { get; set; }
    }
}
