using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Interface;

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
            return View(products);            
        }         
    }
}
