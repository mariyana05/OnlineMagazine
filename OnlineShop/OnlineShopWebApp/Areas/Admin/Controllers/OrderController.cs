using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;


namespace OnlineShopWebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OrderController : Controller
    {
        private readonly IOrdersStorage _ordersStorage;
        public OrderController(IOrdersStorage ordersStorage)
        {
            _ordersStorage = ordersStorage;
        }

        public IActionResult Index()
        {
            var orders = _ordersStorage.GetAll();
            return View(orders);
        }
        public IActionResult Details(Guid id)
        {
            var order = _ordersStorage.GetById(id);
            return View(order);
        }
        [HttpPost]
        public IActionResult UpdateStatus(Guid id, OrderStatusViewModel status)
        {
            _ordersStorage.UpdateStatus(id, status);
            return RedirectToAction(nameof(Index));
        }
    }
}
