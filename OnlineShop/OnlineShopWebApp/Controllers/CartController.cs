using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;
using OnlineShopWebApp.Models;


namespace OnlineShopWebApp.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly IProductsStorage _productsStorage;
        private readonly ICartsStorage _cartsStorage;
        private readonly UserManager<User> _userManager;

        public CartController(IProductsStorage productsStorage, ICartsStorage cartsStorage, UserManager<User> userManager)
        {
            _productsStorage = productsStorage;
            _cartsStorage = cartsStorage;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var userId = _userManager.FindByNameAsync(User);
             var cart = _cartsStorage.GetById(Constants.UserId);

            var cartViewModel = cart.ToCartViewModel();
            return View(cartViewModel);
        }

        public IActionResult Add(int productId)
        {
            var product = _productsStorage.GetById(productId);
            if (product != null)
            {
                _cartsStorage.Add(product, Constants.UserId);
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Reduce(int productId)
        {
            _cartsStorage.Reduce(productId, Constants.UserId);

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Clear()
        {
            _cartsStorage.Clear(Constants.UserId);
            return RedirectToAction(nameof(Index));
        }

    }
}
