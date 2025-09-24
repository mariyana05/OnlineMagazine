using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;
using OnlineShopWebApp.Interface;

namespace OnlineShopWebApp.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductsStorage _productsStorage;
        private readonly ICartsStorage _cartsStorage;

        public CartController(IProductsStorage productsStorage, ICartsStorage cartsStorage)
        {
            _productsStorage = productsStorage;
            _cartsStorage = cartsStorage;
        }

        public static string userId = "user1";
        public IActionResult Index()
        {
            var cart = _cartsStorage.GetById(userId);
            return View(cart);
        }

        public IActionResult Add(int productId)
        {
            var product = _productsStorage.GetById(productId);
            if (product != null)
            {
                _cartsStorage.Add(product, userId);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
