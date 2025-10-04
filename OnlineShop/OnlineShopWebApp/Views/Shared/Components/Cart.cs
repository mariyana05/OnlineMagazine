using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Interface;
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

            var productCount = cart?.Quantity ?? 0;

            return View("Cart", productCount);

        }
    }
}
