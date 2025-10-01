using OnlineShopWebApp.Interface;

namespace OnlineShopWebApp.Models
{
    public class InMemoryFavoritesStorage : IFavoritesStorage
    {
        private static List<FavoriteItem> _favoriteItems = [];
        public void Add(FavoriteItem favoriteItem)
        {
            _favoriteItems.Add(favoriteItem);
        }

        public List<FavoriteItem> GetAll(int userId)
        {
            return _favoriteItems;
        }
    }
}
