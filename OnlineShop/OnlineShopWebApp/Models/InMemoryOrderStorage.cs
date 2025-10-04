using OnlineShopWebApp.Interface;
namespace OnlineShopWebApp.Models
{    
    public class InMemoryOrdersStorage : IOrdersStorage
    {
        private DeliveyUser _deliveyuser;
        private DateTime _date;
        private static List<Order> _order = new List<Order>();
        public InMemoryOrdersStorage (DeliveyUser deliveyUser, DateTime dateTime)
        {            
            _deliveyuser = deliveyUser;
            _date = dateTime;
        }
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
                Items = cart.Items,
                DeliveyUser = _deliveyuser,
                DateTime = _date,
            };
            _order.Add(order);
            
        }
    }
}
