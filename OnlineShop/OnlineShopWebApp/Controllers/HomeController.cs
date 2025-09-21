using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ProductsStorage _productsStorage;
        public HomeController(ProductsStorage productsStorage) 
        { 
            this._productsStorage = productsStorage;
        }               
        public IActionResult Index()
        {
            var products = _productsStorage.Products;
            return View(products);            
        }
        public IActionResult Privacy()
        {
           return View();
        }

        
    }
}
