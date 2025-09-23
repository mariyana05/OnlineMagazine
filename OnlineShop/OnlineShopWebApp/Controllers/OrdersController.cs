using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ICartsStorage _cartsStorage;
        private readonly IOrdersStorage _ordersStorage;
        public OrdersController(ICartsStorage cartsStorage) 
        {
            _cartsStorage = cartsStorage;
        }
        public IActionResult Index()
        {
            var cart = _cartsStorage.GetById(Constants.UserId);
            return View(cart);
        }
        public IActionResult Add()
        {             
            return View();
        }
    }
}
