using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IFavoritesStorage
    {
        Favorite? GetById(string userId);
        void Add(Product product, string userId);
        void Clear (string userId);
        void Delete(int productId, string userId);
    }
}