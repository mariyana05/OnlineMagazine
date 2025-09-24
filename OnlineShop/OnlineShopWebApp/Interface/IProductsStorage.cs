using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IProductsStorage
    {
        List<Product> Products { get; }

        Product? GetById(int id);
    }
}
