using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class RegistrationController : Controller
    { 
        private readonly IUsersStorage _usersStorage;
        public RegistrationController(IUsersStorage usersStorage)
        {
            _usersStorage = usersStorage;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Registration(Registration registration)
        {
            if (registration.Login == registration.Password)
            {
                ModelState.AddModelError("", "Имя и пароль не должны совпадать");
            }
            if (!ModelState.IsValid)
            {
                return View(nameof(Index), registration);
            }
            if (ModelState.IsValid)
            {
                var userAccount = new UserAccount()
                {
                    Name = registration.Login,
                    Password = registration.Password,
                };
                _usersStorage.Add(userAccount);                
            }
            return RedirectToAction(nameof(Index), "Home");
        }
    }
}
