namespace OnlineShopWebApp.Interface
{
    public interface IBasketService
    {
        string GetOrCreateBasketId(HttpContext context);
    }
}
