using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;
using OnlineShop.Db;
using Microsoft.AspNetCore.Authorization;


namespace OnlineShopWebApp.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly IProductsStorage _productsStorage;
        private readonly ICartsStorage _cartsStorage;
        private readonly IUsersStorage _usersStorage;

        public CartController(IProductsStorage productsStorage, ICartsStorage cartsStorage, IUsersStorage usersStorage)
        {
            _productsStorage = productsStorage;
            _cartsStorage = cartsStorage;
            _usersStorage = usersStorage;
        }
         
        public IActionResult Index()
        {                      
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
