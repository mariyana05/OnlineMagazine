using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Interface;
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
            return View(products);            
        }
        public IActionResult Privacy()
        {
           return View();
        }

        
    }
}
