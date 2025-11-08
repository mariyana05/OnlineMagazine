using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Views.Shared.Components.Cart
{
    public class CartViewComponent : ViewComponent
    {
        private readonly ICartsStorage _cartsStorage;
        private readonly UserManager<User> _userManager;
        private readonly IBasketService _basketService;

        public CartViewComponent(ICartsStorage cartsStorage,
            UserManager<User> userManager, IBasketService basketService)
        {
            _cartsStorage = cartsStorage;
            _userManager = userManager;
            _basketService = basketService;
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
                id = _basketService.GetOrCreateBasketId(HttpContext);// вызов метода из контроллера или из сервиса, где реализована логика куки
            }
           
            var cart = _cartsStorage.GetById(id);           
            
            var cartViewModel = cart.ToCartViewModel();
           
            var productCount = cartViewModel?.Quantity ?? 0;

            return View("Cart", productCount);
        }
       
    }
}
