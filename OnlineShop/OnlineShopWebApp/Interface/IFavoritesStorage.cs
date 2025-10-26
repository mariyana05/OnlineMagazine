using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IFavoritesStorage
    {
        Favorite? GetById(string userId);
        void Add(ProductViewModel product, string userId);
        void Clear (string userId);
        void Delete(Guid productId, string userId);
    }
}