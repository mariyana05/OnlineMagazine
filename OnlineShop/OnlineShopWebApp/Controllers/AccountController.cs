using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Areas.Admin.Models;

namespace OnlineShopWebApp.Controllers
{
    public class AccountController : Controller
    {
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
            }
            if (!ModelState.IsValid)
            {
                return View("Index");
            }
            return RedirectToAction (nameof(Index), "Home");
        }

    }
}
