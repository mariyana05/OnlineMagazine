using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductsStorage _productsStorage;

        public ProductController(IProductsStorage productsStorage)
        {
            _productsStorage = productsStorage;
        }
        public IActionResult Index(int productId)
        {
            var product = _productsStorage.GetById(productId);

            return View(product);
        }
        public IActionResult Add()
        {
            return View("NewProduct");
        }
        [HttpPost]
        public IActionResult Add(Product product)
        {
            _productsStorage.Add(product);
            return View("NewProduct");
        }

    }
}
