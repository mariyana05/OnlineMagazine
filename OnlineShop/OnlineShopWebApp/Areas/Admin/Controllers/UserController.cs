using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OnlineShop.Db;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Areas.Admin.Models;
using OnlineShopWebApp.Helpers;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;
using Serilog;
using System.Data;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace OnlineShopWebApp.Areas.Admin.Controllers
{
    [Area(Constants.AdminRoleName)]
    [Authorize(Roles = Constants.AdminRoleName)]
    public class UserController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public UserController(UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public IActionResult Index()
        {
            var users = _userManager.Users.Where(u => !u.IsDeleted).ToList(); 
            return View(users.ToUsersViewModels());
        }
        public IActionResult Add()
        {
            var roles = _roleManager.Roles.ToList();
            var rolesDropdown = roles.GetRolesDropdownItems();

            {
                var newUserAccount = new UserViewModel
                {
                    RolesList = rolesDropdown
                };
                return View(newUserAccount);
            }
        }
        [HttpPost]
        public IActionResult Add(UserViewModel userViewModel)
        {
            var roles = _roleManager.Roles.ToList();
            var rolesDropdown = roles.GetRolesDropdownItems();
            userViewModel.RolesList = rolesDropdown;
            if (userViewModel.Login == userViewModel.Password)
            {
                ModelState.AddModelError("", "Имя и пароль не должны совпадать");
                return View(nameof(Add), userViewModel);
            }
            var user = _userManager.FindByNameAsync(userViewModel.Login).Result;

            if (user != null)
            {
                ModelState.AddModelError("", "Пользователь с таким именем уже существует");
                return View(nameof(Add), userViewModel);
            }
            if (ModelState.IsValid)
            {
                user = new User
                {
                    Email = userViewModel.Login,
                    UserName = userViewModel.Login,
                    SurName = userViewModel.SurName,
                    Name = userViewModel.Name,
                    PhoneNumber = userViewModel.PhoneNumber
                };
                var result = _userManager.CreateAsync(user, userViewModel.Password).Result;
                if (result.Succeeded)
                {
                    _userManager.AddToRoleAsync(user, userViewModel.Role).Wait();
                }
                return RedirectToAction(nameof(Index));
            }
            return View(nameof(Add), userViewModel);
        }
        public IActionResult Details(string id)
        {
            var user = _userManager.FindByIdAsync(id).Result;
            var roles = _userManager.GetRolesAsync(user).Result;
            string role = roles.FirstOrDefault() ?? "Нет роли";
            return View(nameof(Details), user?.ToUserViewModel(role));
        }
        public IActionResult ChangePassword(string login)
        {
            var changePassword = new ChangePassword
            {
                Login = login,
            };
            return View(nameof(ChangePassword), changePassword);
        }
        [HttpPost]
        public IActionResult ChangePassword(ChangePassword changePassword)
        {
            if (changePassword.Login == changePassword.Password)
            {
                ModelState.AddModelError("", "Имя и пароль не должны совпадать");
                return View(nameof(ChangePassword), changePassword);
            }
            if (!ModelState.IsValid)
            {
                return View(changePassword);
            }
            var user = _userManager.FindByNameAsync(changePassword.Login).Result;
            if (user == null)
            {
                ModelState.AddModelError("", "Пользователь с таким именем не найден");
                return View(changePassword);
            }
            var result = _userManager.ChangePasswordAsync(user, changePassword.CurrentPassword, changePassword.Password).Result;
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Index)); // Перенаправление после успешной смены
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(changePassword);
        }
        public IActionResult Update(string login)
        {
            var user = _userManager.FindByNameAsync(login).Result;
            var updateUser = new UpdateUser
            {
                Login = user.UserName,
                SurName = user.SurName,
                Name = user.Name,
                PhoneNumber = user.PhoneNumber
            };

            return View(updateUser);
        }
        [HttpPost]
        public IActionResult Update(UpdateUser updateUser)
        {
            if (!ModelState.IsValid)
            {
                return View(updateUser);
            }

            var user = _userManager.FindByNameAsync(updateUser.Login).Result;
            if (user == null)
            {
                ModelState.AddModelError("", "Пользователь не найден");
                return View(updateUser);

            }
            user.SurName = updateUser.SurName;
            user.Name = updateUser.Name;
            user.PhoneNumber = updateUser.PhoneNumber;

            var result = _userManager.UpdateAsync(user).Result;
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Index));
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(updateUser);
        }
        public IActionResult ChangeRole(string login)
        {
            var user = _userManager.FindByNameAsync(login).Result;
            if (user == null)
            {
                ModelState.AddModelError("", $"Пользователь с логином {login} не найден");
                return View("Error");
            }
            var roles = _userManager.GetRolesAsync(user).Result;
            var currentRole = roles.FirstOrDefault() ?? string.Empty;
            var rolesList = _roleManager.Roles.ToList();
            var rolesDropdown = rolesList.GetRolesDropdownItems();
            var changeRole = new ChangeRole
            {
                Login = login,
                Role = currentRole,
                RolesList = rolesDropdown
            };
            return View(changeRole);
        }

        [HttpPost]
        public IActionResult ChangeRole(ChangeRole changeRole)
        {
            if (!ModelState.IsValid)
            {
                var roles = _roleManager.Roles.ToList();
                var rolesDropdown = roles.GetRolesDropdownItems();
                
                changeRole.RolesList = rolesDropdown;
                return View(changeRole);
            }
            var user = _userManager.FindByNameAsync(changeRole.Login).Result;
            if (user == null)
            {
                ModelState.AddModelError("", $"Пользователь с логином {changeRole.Login} не найден");
                var roles = _roleManager.Roles.ToList();
                var rolesDropdown = roles.GetRolesDropdownItems();
                changeRole.RolesList = rolesDropdown;
                return View(changeRole);
            }
            var currentRoles = _userManager.GetRolesAsync(user).Result;
            var removeResult = _userManager.RemoveFromRolesAsync(user, currentRoles).Result;
            if (!removeResult.Succeeded)
            {
                foreach (var error in removeResult.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(changeRole);
            }
            var addResult = _userManager.AddToRoleAsync(user, changeRole.Role).Result;
            if (!addResult.Succeeded)
            {
                foreach (var error in addResult.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(changeRole);
            }
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(string login)
        {
            var user = _userManager.FindByNameAsync(login).Result;
            if (user == null)
            {
                ModelState.AddModelError("", $"Пользователь с логином {login} не найден");
                return View("Error");                
            }
            user.IsDeleted = true;
            var result = _userManager.UpdateAsync(user).Result;
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
