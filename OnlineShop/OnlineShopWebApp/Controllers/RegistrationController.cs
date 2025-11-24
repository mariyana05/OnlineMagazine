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
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IBasketService _basketService;

        public RegistrationController(UserManager<User> userManager,
            SignInManager<User> signInManager, IBasketService basketService)
        {           
            _userManager = userManager;
            _signInManager = signInManager;
            _basketService = basketService;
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
                var userId = user.Id;
                _basketService.MergeGuestBasketToUserBasket(userId);
                _basketService.MergeGuestFavoriteToUserFavorite(userId);                
                return Redirect(registration.ReturnUrl);
            }
            else
            {
                ModelState.AddModelError("", "Пароль должен быть сложнее");
                return View("Index", registration);
            }
        }
    }
}
