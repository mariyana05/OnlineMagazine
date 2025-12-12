using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;




namespace OnlineShopWebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IBasketService _basketService;
        private readonly ITokenService _tokenService;


        public AccountController(UserManager<User> userManager,
            SignInManager<User> signInManager, IBasketService basketService,
            ITokenService tokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _basketService = basketService;
            _tokenService = tokenService;
           
        }
        public IActionResult Index(string? returnUrl)
        {
            //return View(new Authorization() { ReturnUrl = returnUrl ?? "/" });
            var pendingReview = TempData.Peek("PendingReview")?.ToString();
            var productId = TempData.Peek("ProductId")?.ToString();

            var model = new Authorization
            {
                ReturnUrl = returnUrl ?? "/",
                PendingReviewProductId = productId,
                PendingReviewJson = pendingReview
            };

            return View(model);
        }
        public IActionResult Logout()
        {
            foreach (var cookieKey in Request.Cookies.Keys)
            {
                Response.Cookies.Append(cookieKey, "", new CookieOptions
                {
                    Expires = DateTime.UtcNow.AddDays(-1),
                    Secure = true,
                    HttpOnly = true
                });
                Response.Cookies.Delete(cookieKey);
            }
            _signInManager.SignOutAsync().Wait();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public IActionResult Authorization(Authorization authorization)
        
        {
            if (!ModelState.IsValid)
            {
                return View("Index", authorization);
            }

            var user = _userManager.FindByNameAsync(authorization.Login).Result;
            if (user == null)
            {
                ModelState.AddModelError("", "Такого пользователя не существует");
                return View("Index", authorization);
            }

            if (!_userManager.CheckPasswordAsync(user, authorization.Password).Result)
            {
                ModelState.AddModelError("", "Неверный пароль");
                return View("Index", authorization);
            }

            var result = _signInManager.PasswordSignInAsync(
                authorization.Login,
                authorization.Password, 
                authorization.IsRememberMe, false).Result;
            if (result.Succeeded)
            {   
                var userId = user.Id;
                _basketService.MergeGuestBasketToUserBasket(userId);
                _basketService.MergeGuestFavoriteToUserFavorite(userId);               
                return Redirect(authorization.ReturnUrl);
            }
            else
            {
                ModelState.AddModelError("", "Неверный логин или пароль");
                return View("Index", authorization);
            }

        }
    }
}
