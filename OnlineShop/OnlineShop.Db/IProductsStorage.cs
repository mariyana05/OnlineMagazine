using OnlineShop.Db.Models;
using System;
using System.Collections.Generic;

namespace OnlineShop.Db
{
    public interface IProductsStorage
    {
        Product GetById(Guid id);
        List<Product> GetAll();
        void Add (Product product);
        void Delete(Guid id);
        void Update(Product product);
        List<Product> Search(string text);
    }
}
