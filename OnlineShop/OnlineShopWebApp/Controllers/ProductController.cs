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
        public IActionResult Index(int id)
        {
            var product = _productsStorage.GetById(id);

            return View(product);
        }
        public IActionResult SearchProduct(string query)
        {
            if (query == null)
            {
                return View();
            }               
            var products = _productsStorage.Search(query);
            return View(products);
        }
        

    }
}
