using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;
using OnlineShopWebApp.Interface;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;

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
            var cartViewModel = Mapping.ToCartViewModel(cart);
            var order = new OrderViewModel()
            {
                Items = cartViewModel?.Items,
            };
            return View(order);
        }
        [HttpPost]
        public IActionResult Buy(OrderViewModel order)
        {
            var cart = _cartsStorage.GetById(Constants.UserId);
            if (cart == null)
            {
                return View(nameof(Index), order);
            }
            var cartViewModel = Mapping.ToCartViewModel(cart);
            order.Items = cartViewModel.Items.Select(item => new CartItemViewModel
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
