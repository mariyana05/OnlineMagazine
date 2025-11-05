using Microsoft.AspNetCore.Authorization;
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
        private readonly IUsersStorage _usersStorage;
        private readonly IFavoriteStorage _favoriteStorage;
        public FavoriteController (IProductsStorage productsStorage, IUsersStorage usersStorage, IFavoriteStorage favoriteStorage)
        {
            _productsStorage = productsStorage;
            _usersStorage = usersStorage;
            _favoriteStorage = favoriteStorage;
        }
        public IActionResult Index()
        {
            var favorite = _favoriteStorage.GetById(Constants.UserId);
            return View(favorite?.Products.ToProductViewModels() ?? new List<ProductViewModel>());
        }

        public IActionResult Add(int productId)
        {
            var product = _productsStorage.GetById(productId);
            if (product != null)
            {
                _favoriteStorage.Add(product, Constants.UserId);
            }
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int productId)
        {
            _favoriteStorage.Delete(productId, Constants.UserId);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Clear(string userId)
        {
            _favoriteStorage.Clear(Constants.UserId);
            return RedirectToAction(nameof(Index));
        }
    }
}
