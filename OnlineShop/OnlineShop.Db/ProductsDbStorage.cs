using OnlineShop.Db.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineShop.Db

{
    public class ProductsDbStorage : IProductsStorage
    {
        private readonly DatabaseContext _databaseContext;
        public ProductsDbStorage (DatabaseContext databaseContext)
        {
            _databaseContext = databaseContext;
        }

        //private readonly List<Product> _products =
        //[
        //    new Product(Guid.NewGuid(), "Name1", 10, "Description1"),
        //    new Product(Guid.NewGuid(), "Name2", 20, "Description2"),
        //    new Product(Guid.NewGuid(), "Name3", 30, "Description3")
        //];
        public Product GetById(Guid productId)
        {
            return _databaseContext.Products.FirstOrDefault(x => x.Id == productId);
        }

        public List<Product> GetAll() 
        {
           return _databaseContext.Products.ToList();
        }
        public void Add(Product product)
        {
            _databaseContext.Products.Add(product);
            _databaseContext.SaveChanges();
        }
        public void Delete(Guid id)
        {
            var product = GetById(id);
            if (product != null)
            {
                _databaseContext.Products.Remove(product);
                _databaseContext.SaveChanges();
            }
        }
        public void Update(Product product)
        {
            var upDatingProduct = GetById(product.Id);
            if (upDatingProduct != null)
            {
                upDatingProduct.Name = product.Name;
                upDatingProduct.Cost = product.Cost;
                upDatingProduct.Description = product.Description;
                _databaseContext.SaveChanges();
            }
        }
        public List<Product> Search(string text)
        {
            var products = GetAll();
            if (products == null)
            {
                return new List<Product>();
            }
            var filtered = _databaseContext.Products.Where(product => product.Name!.Contains(text, StringComparison.OrdinalIgnoreCase));
            return filtered.ToList() ?? [];
        }
    }
}


