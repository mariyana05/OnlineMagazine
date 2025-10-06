using OnlineShopWebApp.Interface;

namespace OnlineShopWebApp.Models

{
    public class InMemoryProductsStorage : IProductsStorage
    {
        private static int _instanceCounter = 0;

        private readonly List<Product> _products =
        [
            new Product(++_instanceCounter, "Name1", 10, "Description1"),
            new Product(++_instanceCounter, "Name2", 20, "Description2"),
            new Product(++_instanceCounter, "Name3", 30, "Description3")
        ];
        public Product? GetById(int productId)
        {
            return _products.FirstOrDefault(x => x.Id == productId);
        }

        public List<Product> GetAll() => _products;
        public void Add(Product product)
        {
            product.Id = ++_instanceCounter;
            _products.Add(product);
        }
        public void Delete(int id)
        {
            var product = GetById(id);
            if (product != null)
            {
                _products.Remove(product);
            }
        }
        public void UpDate(Product product)
        {
            var upDatingProduct = GetById(product.Id);
            if (upDatingProduct != null)
            {
                upDatingProduct.Name = product.Name;
                upDatingProduct.Cost = product.Cost;
                upDatingProduct.Description = product.Description;
            }           
        }
        public List<Product> Search(string text)
        {
            var products = GetAll();
            if (products == null)
            {
                return new List<Product>();
            }
              var filtered = products.Where(product => product.Name!.Contains(text, StringComparison.OrdinalIgnoreCase));
            return products.ToList() ?? [];
        }
    }
}
    

