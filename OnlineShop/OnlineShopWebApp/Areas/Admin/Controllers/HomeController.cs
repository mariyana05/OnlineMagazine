using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Areas.Admin.Models;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Area.Admin.Controlles
{

    [Area("Admin")]
    public class HomeController : Controller
    {
        public IActionResult Indexs()
        {
          return View();
        }
       
        public IActionResult Users()
        {
            return View();
        }
    }
}
