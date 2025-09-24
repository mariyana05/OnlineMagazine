using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface ICartsStorage
    {
        void Add(Product product, string userId);
        void Clear(string userId);
        Cart? GetById(string userId);
        //void Increase(int productId, string userId);
        void Reduce(int productId, string userId);
    }

}
