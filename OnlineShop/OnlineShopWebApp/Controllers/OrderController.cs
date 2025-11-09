using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
   //[Authorize]
    public class OrderController : Controller
    {
        private readonly ICartsStorage _cartsStorage;
        private readonly IOrdersStorage _ordersStorage;
        private readonly UserManager<User> _userManager;

        public OrderController(ICartsStorage cartsStorage, IOrdersStorage ordersStorage, 
            UserManager<User> userManager)
        {
            _cartsStorage = cartsStorage;
            _ordersStorage = ordersStorage;
            _userManager = userManager;
        }
        public IActionResult Index()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Account"); // Страница входа
            }
            
            var userId = _userManager.GetUserId(User);
            var cart = _cartsStorage.GetById(userId);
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
            var userId = _userManager.GetUserId(User);
            var cart = _cartsStorage.GetById(userId);
            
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
                UserId = userId
            };
            _ordersStorage.Buy(order);

            _cartsStorage.Clear(userId);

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
