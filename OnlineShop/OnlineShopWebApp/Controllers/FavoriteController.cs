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
        private readonly IFavoriteStorage _favoriteStorage;
        public FavoriteController (IProductsStorage productsStorage, UserManager<User> userManager, IFavoriteStorage favoriteStorage)
        {
            _productsStorage = productsStorage;           
            _favoriteStorage = favoriteStorage;
        }
        public IActionResult Index(string userId)
        {
            var favorite = _favoriteStorage.GetById(userId);
            return View(favorite?.Products.ToProductViewModels() ?? new List<ProductViewModel>());
        }

        public IActionResult Add(int productId, string userId)
        {
            var product = _productsStorage.GetById(productId);
            if (product != null)
            {
                _favoriteStorage.Add(product, userId);
            }
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int productId, string userId)
        {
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
