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
            order.Items = cart.Items.Select(item => new CartItemViewModel
            {
                Id = item.Id,
                Product = item.Product,
                Quantity = item.Quantity,
            }).ToList();
            order.UserId = Constants.UserId;

            if (!ModelState.IsValid)
            {
                return View(nameof(Index), order);
            }

            _ordersStorage.Buy(order);
            _cartsStorage.Clear(Constants.UserId);

            return RedirectToAction(nameof(OrderEnd));
        }
        public IActionResult Success()
        {
            return View();
        }
        public IActionResult OrderEnd()
        {
            return View();
        }
    }
}
