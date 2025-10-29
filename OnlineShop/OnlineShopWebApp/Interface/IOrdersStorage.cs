using OnlineShopWebApp.Areas.Admin.Models;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IOrdersStorage
    {       
        void Buy(OrderViewModel order);
        OrderViewModel? GetById(Guid orderId);
        List<OrderViewModel> GetAll();
        void UpdateStatus(Guid orderId, OrderStatusViewModel status);
    }
}
