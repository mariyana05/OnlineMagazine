using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<AuthService> _logger;

        public AuthService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor, ILogger<AuthService> logger)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }
        public async Task<string> GetOrRefreshTokenAsync()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            var token = session?.GetString("AuthToken");

            // Если токена нет или истек (проверить API /auth/validate)
            if (string.IsNullOrEmpty(token) || !await IsTokenValidAsync(token))
            {
                token = await LoginAsync(); // Автоматический логин
                session?.SetString("AuthToken", token);
            }

            return token;
        }
        private async Task<string> LoginAsync()
        {
            // Используйте сохраненные credentials или запросите у пользователя
            var loginData = new { UserName = "admin", Password = "admin" };
            var response = await _httpClient.PostAsJsonAsync("/api/authentication/login", loginData);
            response.EnsureSuccessStatusCode();
            var tokenResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();
            return tokenResponse.Token;
        }
        private async Task<bool> IsTokenValidAsync(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new("Bearer", token);
            var response = await _httpClient.GetAsync("auth/validate");
            return response.IsSuccessStatusCode;
        }
    }
}
