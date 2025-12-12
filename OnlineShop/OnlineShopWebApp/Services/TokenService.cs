using Microsoft.AspNetCore.Identity;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;
using System.Collections.Concurrent;
using System.Security.Claims;

namespace OnlineShopWebApp.Services
{
    public class TokenService : ITokenService
    {
        private readonly HttpClient _httpClient;
        private readonly UserManager<User> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ConcurrentDictionary<string, string> _tokens = new();

        public TokenService(HttpClient httpClient, UserManager<User> userManager, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<string> GetOrRefreshTokenAsync()
        {
            var userName = _httpContextAccessor.HttpContext?.User?.Identity?.Name;
            if (string.IsNullOrEmpty(userName))
                throw new UnauthorizedAccessException();

            if (_tokens.TryGetValue(userName, out var cachedToken))
                return cachedToken;

            var user = await _userManager.FindByNameAsync(userName);
            if (user == null)
                throw new UnauthorizedAccessException();

            // Берём PasswordHash как "пароль" для второго приложения
            var passwordHash = user.PasswordHash!;

            var loginData = new { UserName = userName, Password = passwordHash };
            var response = await _httpClient.PostAsJsonAsync("api/authentication/login", loginData);
            response.EnsureSuccessStatusCode();

            var tokenResponse = await response.Content.ReadFromJsonAsync<JWTTokenResponse>();
            _tokens[userName] = tokenResponse!.Token;
            return _tokens[userName]!;
        }
    }

}
