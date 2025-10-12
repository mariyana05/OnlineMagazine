using OnlineShopWebApp.Areas.Admin.Models;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IOrdersStorage
    {       
        void Buy(Order order);
        Order? GetById(Guid orderId);
        List<Order> GetAll();
        void UpdateStatus(Guid orderId, OrderStatus status);
    }
}
