using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly IProductsStorage _productsStorage;
        public AdminController(IProductsStorage productsStorage)
        {
            _productsStorage = productsStorage;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Orders()
        {
            return View();
        }
        public IActionResult Products()
        {
            var products = _productsStorage.GetAll();
            return View(products);
        }
        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            _productsStorage.Add(product);
            return RedirectToAction("Products", "Admin");
        }
        public IActionResult DeleteProduct(int id)
        {
            _productsStorage.Delete(id);
            return RedirectToAction("Products");
        }

        public IActionResult Roles()
        {
            return View();
        }
        public IActionResult Users()
        {
            return View();
        }
    }
}
