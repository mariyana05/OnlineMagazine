using OnlineShopWebApp.Interface;
namespace OnlineShopWebApp.Models
{    
    public class InMemoryOrdersStorage : IOrdersStorage
    {
       
        private static List<Order> _order = new List<Order>();             
        
        public void Buy(Order order) 
        {             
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
        public void UpdateStatus(Guid orderId, OrderStatus status)
        {
            var order = GetById(orderId);
            order.Status = status;
        }
    }
}
