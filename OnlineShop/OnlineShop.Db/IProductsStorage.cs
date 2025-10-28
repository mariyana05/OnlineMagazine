using System;
using System.Collections.Generic;

namespace OnlineShop.Db.Models
{
    public interface IProductsStorage
    {
        Product GetById(int id);
        List<Product> GetAll();
        void Add (Product product);
        void Delete(int id);
        void Update(Product product);
        List<Product> Search(string text);
    }
}
