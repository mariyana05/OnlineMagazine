using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Views.Shared.Components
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
            var cartViewModel = new CartViewModel
            {
               

            };
            var productCount = cart.Quantity ?? 0;

            return View("Cart", productCount);

        }
        private static List<CartItemViewModel> ToViewModel(List<CartItem> cartDbItems)
        {
            var cartItems  = new List<CartItemViewModel>();
            foreach (var cartDbItem in cartDbItems)
            {
                var cartItem = new CartItemViewModel
                {
                    Id = cartDbItem.Id,
                    Quantity = cartDbItem.Quantity,
                    Product = new List<CartItemViewModel>()
                };               

            }
            return
        }
    }
}
