namespace OnlineShopWebApp.Interface
{
    public interface IAuthService
    {
        Task<string> GetOrRefreshTokenAsync();
    }
}
