using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IFavoritesStorage
    {
        public Favorite? GetById(string userId);
        void Add(Product product, string userId);
        public void Clear (string userId);
    }
}