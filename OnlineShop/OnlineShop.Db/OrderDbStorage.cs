
using OnlineShop.Db.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineShopWebApp.Models
{
    public class OrdersDbStorage : IOrdersStorage
    {
        private readonly DatabaseContext _databaseContext;
        public OrdersDbStorage(DatabaseContext databaseContext)
        {
            _databaseContext = databaseContext;
        }
        public void Buy(Order order)
        {
            _databaseContext.Orders.Add(order);
        }       

        public List<Order> GetAll()
        {
            return _databaseContext.Orders.ToList() ;
        }
        public Order? GetById(Guid orderId)
        {
            return _databaseContext.Orders.FirstOrDefault(x => x.Id == orderId);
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
