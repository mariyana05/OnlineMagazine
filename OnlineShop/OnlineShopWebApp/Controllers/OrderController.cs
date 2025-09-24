using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;
using OnlineShopWebApp.Interface;

namespace OnlineShopWebApp.Controllers
{
    public class OrderController : Controller
    {
        private readonly ICartsStorage _cartsStorage;
        private readonly IOrdersStorage _ordersStorage;
        private readonly IUsersStorage _usersStorage;
        public OrderController(ICartsStorage cartsStorage, IOrdersStorage ordersStorage, IUsersStorage usersStorage) 
        {
            _cartsStorage = cartsStorage;
            _ordersStorage = ordersStorage;
            _usersStorage = usersStorage;
        }
        public IActionResult Index()
        {
            var cart = _cartsStorage.GetById(id);
            return View(cart);
        }
        public IActionResult Buy()
        {
            var cart = _cartsStorage.GetById(Constants.UserId);
            if (cart != null)
            {
                var order = new Order()
                {
                    Id = Guid.NewGuid(),
                    UserId = cart.User.Id,
                    Items = cart.Items
                };
                _ordersStorage.Add(order);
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
