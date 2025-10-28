namespace OnlineShopWebApp.Models
{
    public class FavoriteViewModel
    {
        public Guid Id { get; set; }
        public string UserId {  get; set; }
        public ProductViewModel ProductViewModel { get; set; }        
    }
}
