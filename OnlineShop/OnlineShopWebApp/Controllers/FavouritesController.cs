using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class FavouritesController : Controller
    {
        private readonly IActionResult _favourites;
        private readonly IProductsStorage _productsStorage;
        private readonly IUsersStorage _usersStorage;

        public FavouritesController (IActionResult favourites, IProductsStorage productsStorage, IUsersStorage _usersStorage)
        public IActionResult Index()
        {
            return View();
        }
    }
}
