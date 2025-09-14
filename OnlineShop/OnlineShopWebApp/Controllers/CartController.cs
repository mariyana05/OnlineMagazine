using Microsoft.AspNetCore.Mvc;

namespace OnlineShopWebApp.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index(int userID)
        {
            return View();
        }

        public IActionResult Add(int productId)
        {
            
            return View();
        }
    }
}
