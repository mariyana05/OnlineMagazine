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
    }
}
