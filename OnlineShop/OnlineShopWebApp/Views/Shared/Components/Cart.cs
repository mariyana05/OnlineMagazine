using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;
using Microsoft.AspNetCore.Identity;

namespace OnlineShopWebApp.Views.Shared.Components.Cart
{
    public class CartViewComponent : ViewComponent
    {
        private readonly UserManager<User> _userManager;
        private readonly ICartsStorage _cartsStorage;
        public CartViewComponent(ICartsStorage cartsStorage, UserManager<User> userManager)
        {
            _cartsStorage = cartsStorage;
            _userManager = userManager;
        }
        public IViewComponentResult Invoke()
        {
            var userId = _userManager.GetUserId(UserClaimsPrincipal);

            var cart = _cartsStorage.GetById(userId);

            var cartViewModel = cart.ToCartViewModel();

            var productCount = cartViewModel?.Quantity ?? 0;

            return View("Cart", productCount);
        }

    }
}
