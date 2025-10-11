using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly IProductsStorage _productsStorage;
        private readonly IOrdersStorage _ordersStorage;
        public AdminController(IProductsStorage productsStorage, IOrdersStorage ordersStorage)
        {
            _productsStorage = productsStorage;
            _ordersStorage = ordersStorage;
        }
        #region Products
        public IActionResult Orders()
        {
            var orders = _ordersStorage.GetAll();
            return View(orders);
        }
        public IActionResult DetailsOrder(Guid id)
        {
            var order = _ordersStorage.GetById(id);
            return View(order);
        }
        public IActionResult UpdateOrderStatus(Guid id, OrderStatus status)
        {
            _ordersStorage.UpdateStatus(id, status);
            return RedirectToAction(nameof(Orders));
        }

        #endregion
        #region Products
        public IActionResult Products()
        {
            var products = _productsStorage.GetAll();
            return View(products);
        }

        public IActionResult AddProduct()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }
            _productsStorage.Add(product);
            return RedirectToAction("Products");
        }
        public IActionResult DeleteProduct(int id)
        {
            _productsStorage.Delete(id);
            return RedirectToAction("Products");
        }
        public IActionResult UpDateProduct(int id)
        {
            var product = _productsStorage.GetById(id);                      
            return View(product);
        }
        [HttpPost]
        public IActionResult UpDateProduct(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }
            _productsStorage.UpDate(product);
            return RedirectToAction("Products");
        }
        #endregion

        public IActionResult Roles()
        {
            return View();
        }
        public IActionResult Users()
        {
            return View();
        }
    }
}
