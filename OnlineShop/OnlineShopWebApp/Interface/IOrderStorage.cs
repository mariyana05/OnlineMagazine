using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IOrdersStorage
    {       
        void Buy(Cart cart, DeliveryUser deliveryUser);
    }
}
