using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db;
using OnlineShop.Db.Models;

namespace OnlineShopWebApp.Views.Shared.Components
{
    public class FavoriteViewComponent : ViewComponent
    {
        private readonly IFavoriteStorage _favoriteStorage;
        private readonly IProductsStorage _productsStorage;
        private readonly UserManager<User> _userManager;

        public FavoriteViewComponent(IFavoriteStorage favoriteStorage, IProductsStorage productsStorage,
            UserManager<User> userManager)
        {
            _favoriteStorage = favoriteStorage;
            _productsStorage = productsStorage;
            _userManager = userManager;
        }
        public IViewComponentResult Invoke()
        {
            var userId = _userManager.GetUserId(UserClaimsPrincipal);
            var favorite = _favoriteStorage.GetById(userId);

            var productCount = favorite?.Products.Count ?? 0;

            return View("Favorite", productCount);

        }
    }
}
