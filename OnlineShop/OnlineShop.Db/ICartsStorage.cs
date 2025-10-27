using System;
using System.Collections.Generic;

namespace OnlineShop.Db.Models
{
    public interface ICartsStorage
    {
        void Add(Product product, string userId);
        void Clear(string userId);
        Cart GetById(string userId);
        void Reduce(Guid productId, string userId);
    }

}
