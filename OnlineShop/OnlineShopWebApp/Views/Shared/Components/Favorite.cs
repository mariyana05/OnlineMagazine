using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Views.Shared.Components
{
    public class FavoriteViewComponent : ViewComponent
    {
        private readonly IFavoriteStorage _favoriteStorage;
        private readonly IProductsStorage _productsStorage;

        public FavoriteViewComponent(IFavoriteStorage favoriteStorage, IProductsStorage productsStorage)
        {
            _favoriteStorage = favoriteStorage;
            _productsStorage = productsStorage;
        }
        public IViewComponentResult Invoke()
        {
            var favorite = _favoriteStorage.GetById(Constants.UserId);

            var productCount = favorite?.Products.Count ?? 0;

            return View("Favorite", productCount);

        }
    }
}
