using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IProductsStorage
    {
        Product? GetById(int id);
        List<Product> GetAll();
        void Add (Product product);
        void Delete(int id);
        void UpDate(Product product);
        List<Product> Search(string text);
    }
}
