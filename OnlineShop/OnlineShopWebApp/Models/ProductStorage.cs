namespace OnlineShopWebApp.Models
{
    public static class ProductStorage
    {
        public static List<Product> Products { get; } = new List<Product>
        {
            new Product("Name1", "Cost1", "Description1"),
            new Product("Name2", "Cost2", "Description2"),
            new Product("Name3", "Cost3", "Description3")
        };
        public static Product? GetProductById(int id)
        {
           return Products.FirstOrDefault (x => x.Id == id);
        }

    }
}
