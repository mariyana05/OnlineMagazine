using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;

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
            return View(orders.ToOrderViewModels());
        }
        public IActionResult Details(Guid id)
        {
            var order = _ordersStorage.GetById(id);
            return View(order.ToOrderViewModel());
        }
        [HttpPost]
        public IActionResult UpdateStatus(Guid id, OrderStatus status)
        {
            _ordersStorage.UpdateStatus(id, status);
            return RedirectToAction(nameof(Index));
        }
    }
}
