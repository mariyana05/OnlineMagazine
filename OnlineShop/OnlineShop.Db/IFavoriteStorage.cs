using System.Collections.Generic;

namespace OnlineShop.Db.Models
{
    public interface IFavoriteStorage
    {
        List<Product> GetById(string userId);
        void Add(Product product, string userId);
        void Clear (string userId);
        void Delete(int productId, string userId);
    }
}