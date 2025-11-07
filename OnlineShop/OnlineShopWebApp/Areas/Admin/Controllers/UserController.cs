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
            var user = _userManager.FindByNameAsync(userViewModel.Name).Result;
            
            if (userViewModel != null)
            {
                ModelState.AddModelError("", "Пользователь с таким именем уже существует");
                return View(nameof(Add), userViewModel);
            }
            if (ModelState.IsValid)
            {
                //_userManager.Add(userViewModel);
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Add), userViewModel);
        }
        //public IActionResult Details(Guid id)
        //{
        //    //var userAccount = _userManager.GetById(id);
        //    //return View(nameof(Details), userAccount);
        //}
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
            if (ModelState.IsValid)
            {
                //_userManager.ChangePassword(changePassword.Login, changePassword.Password);
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(ChangePassword));
        }
        //public IActionResult Update(string login)
        //{
        //    //var user = _userManager.GetByName(login);
        //    //var updateUser = new UpdateUser
        //    //{
        //    //    Login = user.Login,
        //    //    SurName = user.SurName,
        //    //    Name = user.Name,
        //    //    Phone = user.Phone
        //    //};
        //    return View(updateUser);
        //}
        [HttpPost]
        public IActionResult Update(UpdateUser updateUser)
        {
            if (ModelState.IsValid)
            {
                //_userManager.Update(updateUser);
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Update));
        }
        //public IActionResult ChangeRole(string login)
        //{
        //    //var userRole = _userManager.GetRole(login);
        //    //var rolesList = _rolesStorage.GetRolesDropdownItems();
        //    //var changeRole = new ChangeRole
        //    //{
        //    //    Login = login,
        //    //    Role = userRole,
        //    //    RolesList = rolesList
        //    //};
        //    return View(changeRole);
        //}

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
        public IActionResult Delete(string login)
        {
            //_userManager.Delete(login);
            return RedirectToAction(nameof(Index));
        }
    }
}
