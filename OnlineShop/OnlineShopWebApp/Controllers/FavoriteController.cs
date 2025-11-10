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
    public class FavoriteController : Controller
    {
        
        private readonly IProductsStorage _productsStorage;
        private readonly UserManager<User> _userManager;
        private readonly IFavoriteStorage _favoriteStorage;
        public FavoriteController (IProductsStorage productsStorage, UserManager<User> userManager, IFavoriteStorage favoriteStorage)
        {
            _productsStorage = productsStorage;
            _userManager = userManager;
            _favoriteStorage = favoriteStorage;
        }
        public IActionResult Index()
        {
            var userId = _userManager.GetUserId(User);
            var favorite = _favoriteStorage.GetById(userId);
            return View(favorite?.Products.ToProductViewModels() ?? new List<ProductViewModel>());
        }

        public IActionResult Add(int productId)
        {
            var product = _productsStorage.GetById(productId);
            if (product != null)
            {
                var userId = _userManager.GetUserId(User);
                _favoriteStorage.Add(product, userId);
            }
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int productId)
        {
            var userId = _userManager.GetUserId(User);
            _favoriteStorage.Delete(productId, userId);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Clear(string userId)
        {
            
            _favoriteStorage.Clear(userId);
            return RedirectToAction(nameof(Index));
        }
    }
}
