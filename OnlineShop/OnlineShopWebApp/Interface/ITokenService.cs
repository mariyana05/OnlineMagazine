namespace OnlineShopWebApp.Interface
{
    public interface ITokenService
    {
        Task<string> LoginAsync();
        Task<string> GetOrRefreshTokenAsync();
        Task<bool> IsTokenValidAsync(string? token);       
    }
}
