using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;
using OnlineShopWebApp.Models;



namespace OnlineShopWebApp.Controllers
{
    //[Authorize]
    public class CartController : Controller
    {
        private const string BasketIdCookieName = "BasketId";

        private readonly IProductsStorage _productsStorage;
        private readonly ICartsStorage _cartsStorage;
        private readonly UserManager<User> _userManager;

        public CartController(IProductsStorage productsStorage, ICartsStorage cartsStorage,
            UserManager<User> userManager)
        {
            _productsStorage = productsStorage;
            _cartsStorage = cartsStorage;
            _userManager = userManager;
        }
        // Получаем или создаем уникальный идентификатор корзины в cookie
        public string GetOrCreateBasketId()
        {
            if (Request.Cookies.ContainsKey(BasketIdCookieName))
            {

                //Response.Cookies.Delete(BasketIdCookieName);
                return Request.Cookies[BasketIdCookieName];

            }
            else
            {
                var newBasketId = Guid.NewGuid().ToString();
                var cookieOptions = new CookieOptions
                {
                    Path = "/",
                    HttpOnly = true,
                    Expires = DateTimeOffset.UtcNow.AddDays(30)
                };
                Response.Cookies.Append(BasketIdCookieName, newBasketId, cookieOptions);
                return newBasketId;
            }
        }

        public IActionResult Index()
        {

            var userId = _userManager.GetUserId(User);
            string idForCart = userId ?? GetOrCreateBasketId();
            
            var cart = _cartsStorage.GetById(idForCart);   
            var cartViewModel = cart.ToCartViewModel();
            return View(cartViewModel);
        }

        public IActionResult Add(int productId)
        {
            var userId = _userManager.GetUserId(User);
            string idForCart = userId ?? GetOrCreateBasketId();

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
            string idForCart = userId ?? GetOrCreateBasketId();

            _cartsStorage.Reduce(productId, idForCart);
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Clear()
        {
            var userId = _userManager.GetUserId(User);
            string idForCart = userId ?? GetOrCreateBasketId();

            _cartsStorage.Clear(idForCart);
            return RedirectToAction(nameof(Index));
        }
        
    }
}
