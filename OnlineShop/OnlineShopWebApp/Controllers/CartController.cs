using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class CartController : Controller
    {
        public static string userId = "user1";
        public IActionResult Index()
        {
            var cart = CartsStorage.GetById(userId);
            return View(cart);
        }

        public IActionResult Add(int productId)
        {
            var product = ProductsStorage.GetById(productId);
            if (product != null)
            { 
                CartsStorage.Add(product, userId);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
