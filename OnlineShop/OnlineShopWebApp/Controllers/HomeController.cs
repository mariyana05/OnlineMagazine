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
       //private static List<Product> products = new List<Product>
       //     {
       //         new Product ("Name1", "Cost1", "Ddescription1"),
       //         new Product ("Name2", "Cost2", "Ddescription2"),
       //         new Product ("Name3", "Cost3", "Ddescription3")

       //     };

        //public string Index()
        //{
        //    var result = "";
        //    foreach (var product in products)
        //    { 
        //        result += $"{product.Id}\n{product.Name}\n{product.Cost}\n{product.Description}" + "\n\n";
        //    }
        //    return result;
        //}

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
