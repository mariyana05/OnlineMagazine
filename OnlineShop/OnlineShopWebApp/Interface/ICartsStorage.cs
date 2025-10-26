using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface ICartsStorage
    {
        void Add(ProductViewModel product, string userId);
        void Clear(string userId);
        Cart? GetById(string userId);
        void Reduce(Guid productId, string userId);
    }

}
