using Microsoft.AspNetCore.Mvc;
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
        public IActionResult ChangePassword(Guid id)
        {
            var user = _usersStorage.GetById(id);
            return View(nameof(ChangePassword), id);
        }
        [HttpPost]
        public IActionResult ChangePassword(Guid id)
        {
            var user = _usersStorage.GetById(id);
            return View(nameof(ChangePassword), id);
        }
    }
}
