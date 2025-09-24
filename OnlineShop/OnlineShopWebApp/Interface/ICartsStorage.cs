using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface ICartsStorage
    {
        void Add(Product product, int userId);
        void Clear(int userId);
        Cart? GetById(int userId);
        void Reduce(int productId, int userId);
    }

}
