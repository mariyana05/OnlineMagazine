using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;



namespace OnlineShopWebApp.Controllers
{
    //[Authorize]
    public class CartController : Controller
    {
        

        private readonly IProductsStorage _productsStorage;
        private readonly ICartsStorage _cartsStorage;
        private readonly UserManager<User> _userManager;
        private readonly IBasketService _basketService;

        public CartController(IProductsStorage productsStorage, ICartsStorage cartsStorage,
            UserManager<User> userManager, IBasketService basketService)
        {
            _productsStorage = productsStorage;
            _cartsStorage = cartsStorage;
            _userManager = userManager;
            _basketService = basketService;
        }
        

        public IActionResult Index()
        {

            var userId = _userManager.GetUserId(User);
            string idForCart = userId ?? _basketService.GetOrCreateBasketId(HttpContext);
            
            var cart = _cartsStorage.GetById(idForCart);   
            var cartViewModel = cart.ToCartViewModel();
            return View(cartViewModel);
        }

        public IActionResult Add(int productId)
        {
            var userId = _userManager.GetUserId(User);
            string idForCart = userId ?? _basketService.GetOrCreateBasketId(HttpContext);

            var product = _productsStorage.GetById(productId);
            if (product != null)
            {
                _cartsStorage.Add(product, idForCart);
            }
            return RedirectToAction(nameof(Index));
        }
       
        public IActionResult Reduce(int productId)
        {
            var userId = _userManager.GetUserId(User);
            string idForCart = userId ?? _basketService.GetOrCreateBasketId(HttpContext);

            _cartsStorage.Reduce(productId, idForCart);
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Clear()
        {
            var userId = _userManager.GetUserId(User);
            string idForCart = userId ?? _basketService.GetOrCreateBasketId(HttpContext);

            _cartsStorage.Clear(idForCart);
            return RedirectToAction(nameof(Index));
        }
        
    }
}
