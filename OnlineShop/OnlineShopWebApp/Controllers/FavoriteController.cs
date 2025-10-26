using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class FavoriteController : Controller
    {
        
        private readonly IProductsStorage _productsStorage;
        private readonly IUsersStorage _usersStorage;
        private readonly IFavoritesStorage _favoritesStorage;
        public FavoriteController (IProductsStorage productsStorage, IUsersStorage usersStorage, IFavoritesStorage favoritesStorage)
        {
            _productsStorage = productsStorage;
            _usersStorage = usersStorage;
            _favoritesStorage = favoritesStorage;
        }

        public IActionResult Index()
        {
            var favorite = _favoritesStorage.GetById(Constants.UserId);
            return View(favorite);
        }
        public IActionResult Add(Guid productId)
        {
            var product = _productsStorage.GetById(productId);
            if (product != null)
            {
                //_favoritesStorage.Add(product, Constants.UserId);
            }
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(Guid productId)
        {
            _favoritesStorage.Delete(productId, Constants.UserId);
            return RedirectToAction(nameof(Index));
        }
    }
}
