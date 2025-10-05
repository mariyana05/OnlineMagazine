using OnlineShopWebApp.Interface;

namespace OnlineShopWebApp.Models

{   
    public class InMemoryProductsStorage : IProductsStorage
    {
       
        private readonly List<Product> _products =
        [
            new Product(1, "Name1", 10, "Description1"),
            new Product(2, "Name2", 20, "Description2"),
            new Product(3, "Name3", 30, "Description3")
        ];        
        public Product? GetById(int productId)
        {
            return _products.FirstOrDefault(x => x.Id == productId);
        }

        public List<Product> GetAll() => _products;
        public void Add(Product product)
        { 
            _products.Add(product);
        }

    }
}
