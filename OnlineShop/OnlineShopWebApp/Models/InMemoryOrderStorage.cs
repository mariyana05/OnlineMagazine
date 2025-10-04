using OnlineShopWebApp.Interface;
namespace OnlineShopWebApp.Models
{    
    public class InMemoryOrdersStorage : IOrdersStorage
    {
       
        private static List<Order> _order = new List<Order>();
             
        
        public void Buy(Cart cart, DeliveryUser deliveryUser) 
        {             
           
            var order = new Order()
            {
                Id = Guid.NewGuid(),
                UserId = cart.UserId,
                Items = cart.Items,
                DeliveryUser = deliveryUser,
            };
             order.DeliveryUser.Id = Guid.NewGuid();
             order.CreationDateTime = DateTime.Now;
            _order.Add(order);
            
        }
    }
}
