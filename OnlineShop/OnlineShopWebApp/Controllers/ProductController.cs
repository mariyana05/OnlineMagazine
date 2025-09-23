using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class ProductController : Controller
    {
        private readonly InMemoryProductsStorage _productsStorage;

        public ProductController(InMemoryProductsStorage productsStorage)
        {
            _productsStorage = productsStorage;
        }

        public IActionResult Index(int id)
        {
            var product = _productsStorage.GetById(id);
            
            return View(product);
        }
    }
}
