namespace OnlineShopWebApp.Models
{
    public interface IOrdersStorage
    {
        void Add(Order order);
    }
    public class InMemoryOrderStorage : IOrdersStorage
    {
        public static List<Order> _order = [];
        public void Add(Order order) 
        { 
            _order.Add(order);
        }    
    }
}
