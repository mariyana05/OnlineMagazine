using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class ProductController : Controller
    {
        public string Index(int id)
        {
            var product = ProductStorage.GetProductById(id);
            if (product == null)
            {
                return "Продукт не найден";
            }           
            return $"Id{product.Id}\n{product.Name}\nCost{product.Cost}\n{product.Description}";
        }
    }
}
