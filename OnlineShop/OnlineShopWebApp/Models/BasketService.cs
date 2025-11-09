using OnlineShopWebApp.Interface;

namespace OnlineShopWebApp.Models
{
    public class BasketService : IBasketService
    {
        private const string BasketIdCookieName = "BasketId";
        private readonly IHttpContextAccessor _httpContextAccessor;

        public BasketService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetOrCreateBasketId()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context.Request.Cookies.ContainsKey(BasketIdCookieName))
            {
                return context.Request.Cookies[BasketIdCookieName];
            }
            else
            {
                var newId = Guid.NewGuid().ToString();
                var cookieOptions = new CookieOptions
                {
                    Path = "/",
                    HttpOnly = true,
                    Expires = DateTimeOffset.UtcNow.AddDays(30)
                };
                context.Response.Cookies.Append(BasketIdCookieName, newId, cookieOptions);
                return newId;
            }
        }
    }
}
