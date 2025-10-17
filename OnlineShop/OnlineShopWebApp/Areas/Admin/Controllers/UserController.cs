using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Areas.Admin.Models;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;


namespace OnlineShopWebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserController : Controller
    {
        private readonly IUsersStorage _usersStorage;
        public UserController(IUsersStorage usersStorage)
        {
            _usersStorage = usersStorage;
        }
        public IActionResult Index()
        {
            var users = _usersStorage.GetAll();
            return View(users);
        }
        public IActionResult Details(Guid id)
        {
            var user = _usersStorage.GetById(id);
            return View(nameof(Details), user);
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
    }
}
