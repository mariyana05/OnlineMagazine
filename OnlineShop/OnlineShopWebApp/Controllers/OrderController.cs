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
        public IActionResult Buy(Order order)
        {            
            var cart = _cartsStorage.GetById(Constants.UserId);
            if (cart == null)
            {
                return View(nameof(Index), order);
            }
            order.Items = cart?.Items;
            order.UserId = Constants.UserId;

            if (!ModelState.IsValid)
            {
                return View(nameof(Index), order);
            }
            
            if (cart != null)
            {
                _ordersStorage.Buy(order);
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
