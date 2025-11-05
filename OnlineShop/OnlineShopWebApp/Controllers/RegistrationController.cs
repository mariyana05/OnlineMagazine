using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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
            return View(new Registration(){ ReturnUrl = returnUrl ?? "/"});
        }
        [HttpPost]
        public IActionResult Registration(Registration registration)
        {
            if (registration.Login == registration.Password)
            {
                ModelState.AddModelError("", "Имя и пароль не должны совпадать");
                return View("Index");
            }
            var userExist = _usersStorage.GetByName(registration.Login);
            if (userExist != null)
            {
                ModelState.AddModelError("", "Пользователь с таким именем уже существует");
                return View("Index");
            }
            if (ModelState.IsValid)
            {
                var result = _signInManager.PasswordSignInAsync(authorization.Login,
                    authorization.Password, authorization.IsRememberMe, false).Result;
            }
            return Redirect(registration.ReturnUrl);            
        }
    }
}
