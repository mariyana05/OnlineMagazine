using OnlineShop.Db.Models;
using OnlineShopWebApp.Interface;


namespace OnlineShopWebApp.Models
{
    public class BasketService : IBasketService
    {
        private readonly ICartsStorage _cartsStorage;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IFavoriteStorage _favoriteStorage;
        private const string BasketIdCookieName = "BasketId";

        public BasketService(ICartsStorage cartsStorage, IHttpContextAccessor httpContextAccessor, IFavoriteStorage favoriteStorage)
        {
            _cartsStorage = cartsStorage;
            _httpContextAccessor = httpContextAccessor;
            _favoriteStorage = favoriteStorage;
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
        /// <summary>
        /// Объединяет корзину гостя с корзиной авторизованного пользователя,
        /// обновляет cookie с новым идентификатором корзины пользователя
        /// </summary>
        public void MergeGuestBasketToUserBasket(string userId) 
        {
            var context = _httpContextAccessor.HttpContext;

            var guestBasketId = GetOrCreateBasketId();
            var guestCart = _cartsStorage.GetById(guestBasketId);
            var userCart = _cartsStorage.GetById(userId);

            if (guestCart != null)
            {
                if (userCart == null)
                {
                    guestCart.UserId = userId;
                    foreach (var item in guestCart.Items)
                    {
                        item.Cart.Id = guestCart.Id;
                    }
                    _cartsStorage.Update(guestCart);
                }
                else
                {
                    foreach (var item in guestCart.Items)
                    {
                        var existingItem = userCart.Items.FirstOrDefault(i => i.Product.Id == item.Product.Id);
                        if (existingItem != null)
                        {
                            existingItem.Quantity += item.Quantity;
                        }
                        else
                        {
                            item.Cart.Id = userCart.Id;
                            userCart.Items.Add(item);
                        }
                    }
                    _cartsStorage.Update(userCart);
                    _cartsStorage.Clear(guestBasketId);
                }
                var cookieOptions = new CookieOptions
                {
                    Path = "/",
                    HttpOnly = true,
                    Expires = DateTimeOffset.UtcNow.AddDays(30)
                };
                context.Response.Cookies.Append(BasketIdCookieName, userId, cookieOptions);
            }
        }
        public void MergeGuestFavoriteToUserFavorite(string userId)
        {
            var context = _httpContextAccessor.HttpContext;

            var guestFavoriteId = GetOrCreateBasketId();
            var guestFavorite = _favoriteStorage.GetById(guestFavoriteId);
            var userFavorite = _favoriteStorage.GetById(userId);

            if (guestFavorite != null)
            {
                if (userFavorite == null)
                {
                    guestFavorite.UserId = userId;
                    guestFavorite.Products = guestFavorite.Products;
                    _favoriteStorage.Update(guestFavorite);
                }
                else
                {
                    foreach (var product in guestFavorite.Products)
                    {
                        var existingProduct = userFavorite.Products.FirstOrDefault(product => product.Id == product.Id);
                        if (existingProduct == null)                        
                        {
                            userFavorite.Products.Add(product);                           
                        }
                    }
                    _favoriteStorage.Update(userFavorite);
                    _favoriteStorage.Clear(guestFavorite.Id.ToString());
                }
                var cookieOptions = new CookieOptions
                {
                    Path = "/",
                    HttpOnly = true,
                    Expires = DateTimeOffset.UtcNow.AddDays(30)
                };
                context.Response.Cookies.Append(BasketIdCookieName, userId, cookieOptions);
            }
        }
    }
}
