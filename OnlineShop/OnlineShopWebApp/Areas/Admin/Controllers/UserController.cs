using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OnlineShopWebApp.Areas.Admin.Models;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;
using Serilog;
using System.Data;


namespace OnlineShopWebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserController : Controller
    {
        private readonly IUsersStorage _usersStorage;
        private readonly IRolesStorage _rolesStorage;
        public UserController(IUsersStorage usersStorage, IRolesStorage rolesStorage)
        {
            _usersStorage = usersStorage;
            _rolesStorage = rolesStorage;
        }
        public IActionResult Index()
        {
            var users = _usersStorage.GetAll();
            return View(users);
        }
        public IActionResult Add()
        {
            var roles = _rolesStorage.GetAll();
            {
                var newUserAccount = new UserAccount
                {
                    RolesList = roles.Select(r => new SelectListItem
                    {
                        Value = r.Name,
                        Text = r.Name,
                    })
                };
                return View(newUserAccount);
            }            
        }
        [HttpPost]
        public IActionResult Add(UserAccount newUserAccount)
        {
            var roles = _rolesStorage.GetAll();
            newUserAccount.RolesList = roles.Select(r => new SelectListItem
            {
                Value = r.Name,
                Text = r.Name,
            }); 
            if (newUserAccount.Login == newUserAccount.Password)
            {
                ModelState.AddModelError("", "Имя и пароль не должны совпадать");
                return View(nameof(Add), newUserAccount);
            }
            var userExists = _usersStorage.GetByName(newUserAccount.Login);
            if (userExists != null)
            {
                ModelState.AddModelError("", "Пользователь с таким именем уже существует");
                return View(nameof(Add), newUserAccount);
            }            
            if (ModelState.IsValid)
            {
                _usersStorage.Add(newUserAccount);
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Add), newUserAccount); 
        }
        public IActionResult Details(Guid id)
        {
            var userAccount = _usersStorage.GetById(id);
            return View(nameof(Details), userAccount);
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
            if (ModelState.IsValid)
            {
                _usersStorage.ChangePassword(changePassword.Login, changePassword.Password);
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(ChangePassword));
        }
        public IActionResult Update(string login)
        {
            var userAccount = _usersStorage.GetByName(login);
            return View(userAccount);
        }
        [HttpPost]
        public IActionResult Update(UserAccount userAccount)
        {
            if (ModelState.IsValid)
            {
                _usersStorage.Update(userAccount);
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Update));
        }
        public IActionResult ChangeRole(string login)
        {
            var userRole = _usersStorage.GetRole(login);
            var roles = _rolesStorage.GetAll();            
            var changeRole = new ChangeRole
            {
                Login = login,
                Role = userRole,
                RolesList = roles.Select(r => new SelectListItem
                {
                    Value = r.Name,
                    Text = r.Name,                    
                })
            };
            return View(changeRole);
        }           
        
        [HttpPost]
        public IActionResult ChangeRole(ChangeRole сhangeRole)
        {
            if (ModelState.IsValid)
            {                
                _usersStorage.ChangeRole(сhangeRole.Login, сhangeRole.Role);
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(ChangeRole));
        }
        public IActionResult Delete(string login)
        {
            _usersStorage.Delete(login);
            return RedirectToAction(nameof(Index));
        }
    }
}
