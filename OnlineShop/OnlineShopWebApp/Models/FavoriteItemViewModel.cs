using OnlineShop.Db.Models;

namespace OnlineShopWebApp.Models
{
    public class FavoriteItemViewModel
    {
        public Guid FavoriteId { get; set; }        
        public ProductViewModel Product { get; set; }
    }
}
