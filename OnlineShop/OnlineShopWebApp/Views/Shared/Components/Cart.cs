using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Views.Shared.Components
{
    public class CartViewComponent : ViewComponent
    {
        private readonly ICartsStorage _cartsStorage;
        public CartViewComponent (ICartsStorage cartsStorage)
        {
            _cartsStorage = cartsStorage;
        }
         public IViewComponentResult Invoke()
        {
            var catr = _cartsStorage.GetById(Constants.UserId);
            if (catr != null) 
            {
            var productCount = cart.
           
            }
            return View();

        }
}
