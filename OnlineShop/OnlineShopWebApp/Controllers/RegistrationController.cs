using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class RegistrationController : Controller
    {
        public IActionResult Index()
        {
            return View(nameof(Index));
        }
        [HttpPost]
        public IActionResult Registration(Registration registration)
        {
            if (registration.Login == registration.Password)
            {
                ModelState.AddModelError("", "Логин и пароль не должны совпадать");
            }
            if (!ModelState.IsValid)
            {
                return View(nameof(Index));
            }
            return RedirectToAction(nameof(Index), "Home");
        }
    }
}
