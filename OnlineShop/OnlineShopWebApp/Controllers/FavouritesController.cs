using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class FavouritesController : Controller
    {
        
        private readonly IProductsStorage _productsStorage;
        private readonly IUsersStorage _usersStorage;

        public FavouritesController (IProductsStorage productsStorage, IUsersStorage _usersStorage)
        public IActionResult Index()
        {
            return View();
        }
    }
}
