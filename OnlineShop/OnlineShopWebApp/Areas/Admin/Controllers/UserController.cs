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
        public IActionResult ChangePassword(string name)
        {
            var changePassword = new ChangePassword
            {
                Name = name,
            };
            return View(nameof(ChangePassword), changePassword);
        }
        [HttpPost]
        public IActionResult ChangePassword(ChangePassword changePassword)
        {
            var user = _usersStorage.ChangePassword(changePassword.Name, changePassword.Password);
            return View(nameof(ChangePassword));
        }
    }
}
