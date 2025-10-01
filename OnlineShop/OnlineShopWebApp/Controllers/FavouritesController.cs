using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class FavouritesController : Controller
    {
        
        private readonly IProductsStorage _productsStorage;
        private readonly IUsersStorage _usersStorage;
        private readonly IFavoritesStorage _favoritesStorage;
        public FavouritesController (IProductsStorage productsStorage, IUsersStorage usersStorage, IFavoritesStorage favoritesStorage)
        {
            _productsStorage = productsStorage;
            _usersStorage = usersStorage;
            _favoritesStorage = favoritesStorage;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Add(int productId)
        {
            var product = _productsStorage.GetById(productId);
            if (product != null)
            {
                _favoritesStorage.Add(product, Constants.UserId);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
