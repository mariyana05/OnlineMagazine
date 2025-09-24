using OnlineShopWebApp.Interface;
namespace OnlineShopWebApp.Models
{    
    public class InMemoryOrdersStorage : IOrdersStorage
    {
        private static List<Order> _order = [];
        public void Add(Order order) 
        { 
            _order.Add(order);
        }    
    }
}
