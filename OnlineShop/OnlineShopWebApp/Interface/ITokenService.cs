
namespace OnlineShopWebApp.Interface
{
    public interface ITokenService
    {        
        Task<string> GetOrRefreshTokenAsync();
    }
}
