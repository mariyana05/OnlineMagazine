using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IFavoritesStorage
    {
        void Add(Product product, string userId);
        List<FavoriteItem> GetAll(int userId);
    }
}