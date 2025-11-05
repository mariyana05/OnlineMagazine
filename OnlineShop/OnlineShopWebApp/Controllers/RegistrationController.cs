using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Areas.Admin.Models;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;
using System.Net;

namespace OnlineShopWebApp.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly IUsersStorage _usersStorage;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public RegistrationController(IUsersStorage usersStorage, UserManager<User> userManager,
            SignInManager<User> signInManager)
        {
            _usersStorage = usersStorage;
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public IActionResult Index(string? returnUrl)
        {
            return View(new Registration() { ReturnUrl = returnUrl ?? "/" });
        }
        [HttpPost]
        public IActionResult Registration(Registration registration)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", registration);
            }

            if (registration.Login == registration.Password)
            {
                ModelState.AddModelError("Password", "Имя и пароль не должны совпадать");
                return View("Index", registration);
            }

            if (_userManager.FindByNameAsync(registration.Login).Result != null)
            {
                ModelState.AddModelError("Login", "Пользователь с таким именем уже существует");
                return View("Index", registration);
            }

            User user = new User() { Email = registration.Login, UserName = registration.Login };
            var result = _userManager.CreateAsync(user, registration.Password).Result;

            if (result.Succeeded)
            {
                _userManager.AddToRoleAsync(user, Constants.UserRoleName).Wait();
                _signInManager.SignInAsync(user, false).Wait();
                return Redirect(registration.ReturnUrl);
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View("Index", registration);
            }
        }
    }
}
