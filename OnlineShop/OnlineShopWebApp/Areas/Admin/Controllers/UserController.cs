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


namespace OnlineShopWebApp.Areas.Admin.Controllers
{
    [Area(Constants.AdminRoleName)]
    [Authorize(Roles = Constants.AdminRoleName)]
    public class UserController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly IRolesStorage _rolesStorage;
        public UserController(UserManager<User> userManager, IRolesStorage rolesStorage)
        {
            _userManager = userManager;
            _rolesStorage = rolesStorage;
        }
        public IActionResult Index()
        {
            var users = _userManager.Users.ToList();
            return View(users.ToUsersViewModels());
        }
        public IActionResult Add()
        {
            var rolesList = _rolesStorage.GetRolesDropdownItems();
            {
                var newUserAccount = new UserViewModel
                {
                    RolesList = rolesList
                };
                return View(newUserAccount);
            }
        }
        [HttpPost]
        public IActionResult Add(UserViewModel userViewModel)
        {
            var rolesList = _rolesStorage.GetRolesDropdownItems();
            userViewModel.RolesList = rolesList;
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
            var roles = _userManager.GetRolesAsync(user).Result;
            var currentRole = roles.FirstOrDefault();
            var rolesList = _rolesStorage.GetRolesDropdownItems();
            var changeRole = new ChangeRole
            {
                Login = login,
                Role = currentRole,
                RolesList = rolesList
            };
            return View(changeRole);
        }

        [HttpPost]
        public IActionResult ChangeRole(ChangeRole сhangeRole)
        {
            if (ModelState.IsValid)
            {
                //_userManager.ChangeRole(сhangeRole.Login, сhangeRole.Role);
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(ChangeRole));
        }
        public IActionResult Delete(string name)
        {
            //_userManager.Delete(login);
            return RedirectToAction(nameof(Index));
        }
    }
}
