using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface ICartsStorage
    {
        void Add(Product product, string userId);
        Cart? GetById(string userId);
    }

}
