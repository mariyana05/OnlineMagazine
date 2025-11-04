
using System;
using System.Collections.Generic;

namespace OnlineShop.Db.Models
{
    public interface IOrdersStorage
    {       
        void Buy(Order order);
        Order? GetById(Guid orderId);
        List<Order> GetAll();
        void UpdateStatus(Guid orderId, OrderStatus status);
    }
}
