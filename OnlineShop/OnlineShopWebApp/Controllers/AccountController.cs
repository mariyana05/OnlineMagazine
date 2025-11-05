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
        public IActionResult Index(string? returnUrl)
        {
            return View(new Authorization() { ReturnUrl = returnUrl ?? "/"});
        }
        public IActionResult Logout()
        {
            _signInManager.SignOutAsync().Wait();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public IActionResult Authorization(Authorization authorization)
        {

                   
            if (ModelState.IsValid)
            {
                var result = _signInManager.PasswordSignInAsync(authorization.Login,
                    authorization.Password, authorization.IsRememberMe, false).Result;
                if (result.Succeeded)
                {
                    return Redirect(authorization.ReturnUrl);
                }
                else
                {
                    ModelState.AddModelError("", "Неверный логин или пароль");
                }
            }
            return View("Index");
            
        }

    }
}
