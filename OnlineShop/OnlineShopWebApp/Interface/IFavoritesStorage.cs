using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IFavoritesStorage
    {
        void Add(FavoriteItem favoriteItem);
        List<FavoriteItem> GetAll(int userId);
    }
}