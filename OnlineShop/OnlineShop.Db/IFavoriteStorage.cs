

using OnlineShop.Db.Models;

namespace OnlineShop.Db
{
    public interface IFavoriteStorage
    {
        Favorite GetById(string userId);
        void Add(Product product, string userId);
        void Clear (string userId);
        void Delete(int productId, string userId);
    }
}