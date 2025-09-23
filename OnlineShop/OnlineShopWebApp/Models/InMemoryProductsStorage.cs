namespace OnlineShopWebApp.Models
{
    public interface IProductsStorage
    {
        List<Product> Products { get; }

        Product? GetById(int id);
    }

    public class InMemoryProductsStorage : IProductsStorage
    {
        public List<Product> Products { get; } = new List<Product>
        {
            new Product("Name1", 10, "Description1"),
            new Product("Name2", 20, "Description2"),
            new Product("Name3", 30, "Description3")
        };
        public Product? GetById(int id)
        {
            return Products.FirstOrDefault(x => x.Id == id);
        }

    }
}
