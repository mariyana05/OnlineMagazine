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
    public class FavoriteController : Controller
    {

        private readonly IProductsStorage _productsStorage;
        private readonly IFavoriteStorage _favoriteStorage;
        private readonly UserManager<User> _userManager;
        private readonly IBasketService _basketService;
        public FavoriteController(IProductsStorage productsStorage, UserManager<User> userManager, IFavoriteStorage favoriteStorage,
            IBasketService basketService)
        {
            _productsStorage = productsStorage;
            _favoriteStorage = favoriteStorage;
            _userManager = userManager;
            _basketService = basketService;
        }
        public IActionResult Index()
        {
            var userId = _userManager.GetUserId(User);
            var favoriteId = userId ?? _basketService.GetOrCreateBasketId();
            
            var favorite = _favoriteStorage.GetById(favoriteId);
            var favoriteViewModel = favorite.ToFavoriteViewModel();
            return View(favoriteViewModel);
        }

        public IActionResult Add(int productId)
        {
            var userId = _userManager.GetUserId(User);
            var favoriteId = userId ?? _basketService.GetOrCreateBasketId(); 
            var product = _productsStorage.GetById(productId);
            if (product != null)
            {
                _favoriteStorage.Add(product, favoriteId);
            }
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int productId)
        {
            var userId = _userManager.GetUserId(User);
            var favoriteId = userId ?? _basketService.GetOrCreateBasketId();
            _favoriteStorage.Delete(productId, favoriteId);
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Clear()
        {
            var userId = _userManager.GetUserId(User);
            var favoriteId = userId ?? _basketService.GetOrCreateBasketId();
            _favoriteStorage.Clear(favoriteId);
            return RedirectToAction(nameof(Index));
        }
    }
}
