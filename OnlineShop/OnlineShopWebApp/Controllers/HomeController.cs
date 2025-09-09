using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
       private static List<Product> _products = new List<Product>
            {
                new Product (1, "Name1", 1),
                new Product (2, "Name2", 2 ),
                new Product (3, "Name3", 3 )

            };

        public string Index()
        {
            var result = "";
            foreach (var product in _products)
            { 
                result += $"Id{product.Id}\n{product.Name}\nCost{product.Cost}" + "\n\n";
            }
            return result;
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
