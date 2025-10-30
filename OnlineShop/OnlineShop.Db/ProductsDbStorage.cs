using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineShop.Db.Models

{
    public class ProductsDbStorage : IProductsStorage
    {
        private readonly DatabaseContext _databaseContext;        
        public ProductsDbStorage (DatabaseContext databaseContext)
        {
            _databaseContext = databaseContext;
        }
        public Product GetById(int productId)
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
        public void Delete(int id)
        {
            var product = _databaseContext.Products
                .Include(items => items.CartItems)
                .FirstOrDefault(product => product.Id == id);

            if (product != null)
            {
                foreach (var item in product.CartItems.ToList())
                {
                    _databaseContext.CartItems.Remove(item);
                }
                _databaseContext.Products.Remove(product);
                _databaseContext.SaveChanges();
            }
        }
        public void Update(Product product)
        {
            var updatingProduct = GetById(product.Id);
            if (updatingProduct != null)
            {
                updatingProduct.Name = product.Name;
                updatingProduct.Cost = product.Cost;
                updatingProduct.Description = product.Description;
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
            //var filtered = _databaseContext.Products.Where(product => product.Name!.Contains(text, StringComparison.OrdinalIgnoreCase));
            //return filtered.ToList() ?? [];
            var filtered = products.Where(product => product.Name.Contains(text, StringComparison.OrdinalIgnoreCase));
            return filtered.ToList();
        }
    }
}


