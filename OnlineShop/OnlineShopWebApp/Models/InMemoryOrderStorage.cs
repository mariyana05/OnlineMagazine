using OnlineShopWebApp.Interface;
namespace OnlineShopWebApp.Models
{    
    public class InMemoryOrdersStorage : IOrdersStorage
    {
        
        private static List<Order> _order = new List<Order>();
        public void Add(Order order) 
        { 
            _order.Add(order);
        }  
        
        public void Buy(Cart cart) 
        {
            var order = new Order()
            {
                Id = Guid.NewGuid(),
                UserId = cart.UserId,
                Items = cart.Items
            };
            _order.Add(order);
            
        }
    }
}
