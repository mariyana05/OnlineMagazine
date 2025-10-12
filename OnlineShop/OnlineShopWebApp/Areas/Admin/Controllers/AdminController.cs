using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Area.Admin.Controlles
{

    [Area("Admin")]
    public class AdminController : Controller
    {
        private readonly IProductsStorage _productsStorage;
        private readonly IOrdersStorage _ordersStorage;
        private readonly IRolesStorage _rolesStorage;
        public AdminController(IProductsStorage productsStorage, IOrdersStorage ordersStorage, IRolesStorage rolesStorage)
        {
            _productsStorage = productsStorage;
            _ordersStorage = ordersStorage;
            _rolesStorage = rolesStorage;
        }
        #region Orders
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
        #region Roles
        public IActionResult Roles()
        {
            var roles = _rolesStorage.GetAll();
            return View(roles);
        }
        public IActionResult AddRole()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddRole(Role role)
        {
            var existingRole = _rolesStorage.GetByName(role.Name);
            if (existingRole != null)
            {
                ModelState.AddModelError("", "Такая роль уже существует");
            }
            if (!ModelState.IsValid)
            {
                return View(role);
            }
            _rolesStorage.Add(role);
            
            return RedirectToAction(nameof(Roles));
        }
        public IActionResult DeleteRole(Guid id)
        {
            var existingRole = _rolesStorage.GetById(id);
            if (existingRole != null)
            {
                _rolesStorage.Delete(id);
            }
            return RedirectToAction(nameof(Roles));
        }

        #endregion
        public IActionResult Users()
        {
            return View();
        }
    }
}
