using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;


namespace OnlineShopWebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUsersStorage _usersStorage;
        public AccountController(IUsersStorage usersStorage)
        {
            _usersStorage = usersStorage;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Authorization(Authorization authorization)
        {
            if (authorization.Login == authorization.Password)
            {
                ModelState.AddModelError("", "Имя и пароль не должны совпадать");
                return View("Index");
            }
            
            var userAccount = _usersStorage.GetByName(authorization.Login);
            if (userAccount == null)
            {
                ModelState.AddModelError("", "Такого пользователя не существует");
                return View("Index");
            }

            if(authorization.Password != userAccount.Password)
            {
                ModelState.AddModelError("", "Неверный пароль");
                return View("Index");
            }           

            return RedirectToAction (nameof(Index), "Home");
        }

    }
}
