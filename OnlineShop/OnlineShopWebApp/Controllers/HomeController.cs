using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductsStorage _productsStorage;
        public HomeController(IProductsStorage productsStorage)  
        { 
            _productsStorage = productsStorage;
        }               
        public IActionResult Index() 
        {
            var products = _productsStorage.GetAll();
            
            return View(products.ToProductViewModels());            
        }
        public IActionResult Search(string query)
        {
            if (query == null)
            {
                return View();
            }

            var products = _productsStorage.Search(query);

            return View(products.ToProductViewModels());
        }
    }
}
