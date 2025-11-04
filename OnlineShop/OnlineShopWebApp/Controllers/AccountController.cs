using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;
using OnlineShop.Db.Models;



namespace OnlineShopWebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUsersStorage _usersStorage;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public AccountController(IUsersStorage usersStorage, UserManager<User> userManager,
            SignInManager<User> signInManager)
        {
            _usersStorage = usersStorage;
            _userManager = userManager;
            _signInManager = signInManager;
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
            if (ModelState.IsValid)
            {
                var result = _signInManager.PasswordSignInAsync(authorization.Login,
                    authorization.Password, authorization.IsRememberMe, false).Result;
                if (result.Succeeded)
                {
                    return RedirectToAction(nameof(Index), "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Неверный пароль");
                }
            }
            return View("Index");
            
        }

    }
}
