using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IProductsStorage _productsStorage;
        public ProductController(IProductsStorage productsStorage)
        {
            _productsStorage = productsStorage;
        }
        public IActionResult Index()
        {
            var products = _productsStorage.GetAll();
            return View(products);
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(ProductViewModel product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }
            _productsStorage.Add(product);
            return RedirectToAction(nameof(Index));
        }
        //[HttpPost] метод не помечен но данные принимает
        public IActionResult Delete(int id)
        {
            _productsStorage.Delete(id);
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Update(int id)
        {
            var product = _productsStorage.GetById(id);
            return View(product);
        }
        [HttpPost]
        public IActionResult Update(ProductViewModel product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }
            _productsStorage.Update(product);
            return RedirectToAction(nameof(Index));
        }
    }
}
