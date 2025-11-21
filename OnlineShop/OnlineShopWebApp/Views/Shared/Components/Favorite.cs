using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Interface;

namespace OnlineShopWebApp.Views.Shared.Components
{
    public class FavoriteViewComponent : ViewComponent
    {
        private readonly IFavoriteStorage _favoriteStorage;        
        private readonly UserManager<User> _userManager;
        private readonly IBasketService _basketService;

        public FavoriteViewComponent(IFavoriteStorage favoriteStorage, IBasketService basketService,
            UserManager<User> userManager)
        {
            _favoriteStorage = favoriteStorage;
            _basketService = basketService;
            _userManager = userManager;
        }
        public IViewComponentResult Invoke()
        {
            string id;
            if (User.Identity.IsAuthenticated)
            {
                id = _userManager.GetUserId(UserClaimsPrincipal);
            }
            else
            {
                id = _basketService.GetOrCreateBasketId();
            }
            
            var favorite = _favoriteStorage.GetById(id);
            var productCount = favorite?.Products.Count ?? 0;

            return View("Favorite", productCount);

        }
    }
}
