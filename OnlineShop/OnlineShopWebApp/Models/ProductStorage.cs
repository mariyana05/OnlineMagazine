namespace OnlineShopWebApp.Models
{
    public static class ProductStorage
    {
        public static List<Product> Products { get; } = new List<Product>
        {
            new Product("Name1", 1, "Description1"),
            new Product("Name2", 2, "Description2"),
            new Product("Name3", 3, "Description3")
        };
        public static Product? GetProductById(int id)
        {
           return Products.FirstOrDefault (x => x.Id == id);
        }

    }
}
