using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;
using OnlineShopWebApp.Interface;

namespace OnlineShopWebApp.Controllers
{
    public class OrderController : Controller
    {
        private readonly ICartsStorage _cartsStorage;
        private readonly IOrdersStorage _ordersStorage;
        
        public OrderController(ICartsStorage cartsStorage, IOrdersStorage ordersStorage) 
        {
            _cartsStorage = cartsStorage;
            _ordersStorage = ordersStorage;            
        }
        public IActionResult Index()
        {
            var cart = _cartsStorage.GetById(Constants.UserId);
            var order = new Order()
            {
                Items = cart?.Items,
            };
            return View(order);
        }
        [HttpPost]
        public IActionResult Buy(DeliveryUser deliveyUser)
        {
            
            var cart = _cartsStorage.GetById(Constants.UserId);
            if (cart != null)
            {
                _ordersStorage.Buy(cart, deliveyUser);
                _cartsStorage.Clear(Constants.UserId);
                return View(nameof(OrderEnd));
            }
            return RedirectToAction(nameof(Index), "Home");

        }
        public IActionResult OrderEnd()
        {
            return View();
        }
    }
}
