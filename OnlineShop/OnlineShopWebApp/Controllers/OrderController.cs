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
            var cartViewModel = cart.ToCartViewModel();
            var orderViewModel = new OrderViewModel()
            {
                Items = cartViewModel?.Items,
                
            };
            return View(orderViewModel);
        }
        [HttpPost]
        public IActionResult Buy(OrderViewModel orderViewModel)
        {
            var cart = _cartsStorage.GetById(Constants.UserId);
            
            if (cart == null)
            {
                return View(nameof(Index), orderViewModel);
            }
           
            if (!ModelState.IsValid)
            {
                return View(nameof(Index), orderViewModel);
            }
            var order = new Order
            {
                DeliveryUser = orderViewModel.DeliveryUser.ToDeliveryUserDbModel(),
                Items = cart.Items,
                UserId = Constants.UserId
            };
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
