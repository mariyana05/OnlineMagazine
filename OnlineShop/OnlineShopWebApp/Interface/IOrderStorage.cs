using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IOrdersStorage
    {
        void Add(Order order);
        void Buy(Cart cart);
    }
}
