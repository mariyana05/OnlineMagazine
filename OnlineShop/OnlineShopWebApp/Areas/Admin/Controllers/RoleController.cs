using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Areas.Admin.Models;
using OnlineShopWebApp.Helpers;
using OnlineShopWebApp.Interface;

namespace OnlineShopWebApp.Areas.Admin.Controllers
{
    [Area(Constants.AdminRoleName)]
    [Authorize(Roles = Constants.AdminRoleName)]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        public RoleController(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }
        public IActionResult Index()
        {
            var identityeRoles = _roleManager.Roles.ToList();
            var rolesDropdown = identityeRoles.GetRolesDropdownItems();
            var roles = identityeRoles.Select(r => new Role 
            { 
                Id = Guid.Parse(r.Id),
                Name = r.Name
            }).ToList();

            return View(roles);
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(Role role)
        {
            if (string.IsNullOrWhiteSpace(role.Name))
            {
                ModelState.AddModelError("", "Имя роли не может быть пустым");
                return View();
            }
            var existingRole = _roleManager.FindByNameAsync(role.Name).Result;
            if (existingRole != null)
            {
                ModelState.AddModelError("", "Такая роль уже существует");
                return View();
            }
            var result = _roleManager.CreateAsync(new IdentityRole(role.Name)).Result;
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View();
            }           

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public IActionResult Delete(string id)
        {
            var role = _roleManager.FindByIdAsync(id).Result;
            if (role == null)
            {
                ModelState.AddModelError("", "Роль не найдена");
                return RedirectToAction(nameof(Index));
            }
            var result = _roleManager.DeleteAsync(role).Result;
            if(!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
