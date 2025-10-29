using OnlineShopWebApp.Areas.Admin.Models;
using OnlineShopWebApp.Interface;
namespace OnlineShopWebApp.Models
{
    public class InMemoryOrdersStorage : IOrdersStorage
    {
        private readonly List<OrderViewModel> _order = []; 

        public void Buy(OrderViewModel order)
        {
            order.Id = Guid.NewGuid();
            order.DeliveryUser.Id = Guid.NewGuid();
            order.CreationDateTime = DateTime.Now;           
            _order.Add(order);
        }
        public List<OrderViewModel> GetAll()
        {
            return _order;
        }
        public OrderViewModel? GetById(Guid orderId)
        {
            return _order.FirstOrDefault(x => x.Id == orderId);
        }
        public void UpdateStatus(Guid id, OrderStatusViewModel status)
        {
            var existingOrder = GetById(id);
            if (existingOrder != null)
            {
                existingOrder.Status = status;
            }
        }
    }
}
