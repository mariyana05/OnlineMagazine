using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Views.Shared.Components.Cart
{
    public class CartViewComponent : ViewComponent
    {
        private readonly ICartsStorage _cartsStorage;
        public CartViewComponent(ICartsStorage cartsStorage)
        {
            _cartsStorage = cartsStorage;
        }
        public IViewComponentResult Invoke()
        {
            var cart = _cartsStorage.GetById(Constants.UserId);           
            
            var cartViewModel = Mapping.ToCartViewModel(cart);
           
            var productCount = cartViewModel?.Quantity ?? 0;

            return View("Cart", productCount);

        }
       
    }
}
