
using Microsoft.EntityFrameworkCore;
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
            _databaseContext.SaveChanges();
        }       

        public List<Order> GetAll()
        {
            return _databaseContext.Orders
                .Include(x => x.DeliveryUser)
                .Include(x => x.Items)
                .ThenInclude(x => x.Product)
                .ToList() ;
        }
        public Order? GetById(Guid orderId)
        {
            return _databaseContext.Orders
                .Include(x => x.DeliveryUser)
                .Include(x => x.Items)
                .ThenInclude(x => x.Product)
                .FirstOrDefault(x => x.Id == orderId);
        }    

        public void UpdateStatus(Guid id, OrderStatus status)
        {
            var existingOrder = GetById(id);
            if (existingOrder != null)
            {
                existingOrder.Status = status;
                _databaseContext.SaveChanges();
            }          
            
        }        

    }
}
