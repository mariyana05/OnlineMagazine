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
    }
}
