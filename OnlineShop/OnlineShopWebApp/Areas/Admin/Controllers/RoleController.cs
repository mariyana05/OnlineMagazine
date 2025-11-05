using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db;
using OnlineShopWebApp.Areas.Admin.Models;
using OnlineShopWebApp.Interface;

namespace OnlineShopWebApp.Areas.Admin.Controllers
{
    [Area(Constants.AdminRoleName)]
    [Authorize(Roles = Constants.AdminRoleName)]
    public class RoleController : Controller
    {
        private readonly IRolesStorage _rolesStorage;
        public RoleController(IRolesStorage rolesStorage)
        {
            _rolesStorage = rolesStorage;
        }

        public IActionResult Index()
        {
            var roles = _rolesStorage.GetAll();
            return View(roles);
        }
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Role role)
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

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            _rolesStorage.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
