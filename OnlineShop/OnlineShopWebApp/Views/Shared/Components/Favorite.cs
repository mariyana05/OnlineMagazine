using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Views.Shared.Components
{
    public class FavoriteViewComponent : ViewComponent
    {
        private readonly IFavoriteStorage _favoriteStorage;

        public FavoriteViewComponent(IFavoriteStorage favoriteStorage)
        {
            _favoriteStorage = favoriteStorage;
        }
        public IViewComponentResult Invoke()
        {
            var favorite = _favoriteStorage.GetById(Constants.UserId);

            //var favoriteViewModelProducts = favorite.Products.T;

            //var productCount = cartViewModel?.Quantity ?? 0;

            return View("Favorite", 4);

        }
    }
}
