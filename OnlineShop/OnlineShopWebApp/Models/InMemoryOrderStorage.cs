using OnlineShopWebApp.Areas.Admin.Models;
using OnlineShopWebApp.Interface;
namespace OnlineShopWebApp.Models
{
    public class InMemoryOrdersStorage : IOrdersStorage
    {
        private readonly List<Order> _order = []; 

        public void Buy(Order order)
        {
            order.Id = Guid.NewGuid();
            order.DeliveryUser.Id = Guid.NewGuid();
            order.CreationDateTime = DateTime.Now;           
            _order.Add(order);
        }
        public List<Order> GetAll()
        {
            return _order;
        }
        public Order? GetById(Guid orderId)
        {
            return _order.FirstOrDefault(x => x.Id == orderId);
        }
        public void UpdateStatus(Guid id, OrderStatus status)
        {
            var existingOrder = GetById(id);
            if (existingOrder != null)
            {
                existingOrder.Status = status;
            }
        }
    }
}
