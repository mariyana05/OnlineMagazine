using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Services
{
             public class TokenService : ITokenService
            {
                private readonly HttpClient _httpClientUnauthenticated; // Клиент без авторизационного handler-а
                private string? _cachedToken;

                public TokenService(HttpClient httpClient)
                {
                    _httpClientUnauthenticated = httpClient;
                }

                public async Task<string> LoginAsync()
                {
                    var loginData = new 
                    { 
                        UserName = "admin", 
                        Password = "admin" 
                    };
                    var response = await _httpClientUnauthenticated.PostAsJsonAsync("api/authentication/login", loginData);
                    response.EnsureSuccessStatusCode();
                    var tokenResponse = await response.Content.ReadFromJsonAsync<JWTTokenResponse>();
                    return tokenResponse!.Token;
                }
                public async Task<string> GetOrRefreshTokenAsync()
                {
                    if (string.IsNullOrEmpty(_cachedToken) || !await IsTokenValidAsync(_cachedToken))
                    {
                        _cachedToken = await LoginAsync();
                        Console.WriteLine("New token obtained");
                    }
                    return _cachedToken!;
                }

                public async Task<bool> IsTokenValidAsync(string? token)
                {
                    if (string.IsNullOrEmpty(token)) return false;

                    try
                    {
                        var response = await _httpClientUnauthenticated.PostAsJsonAsync("api/authentication/validate", token);
                        if (response.IsSuccessStatusCode)
                        {
                            var result = await response.Content.ReadFromJsonAsync<ValidationResponse>();
                            return result?.Valid == true;
                        }
                        return false;
                    }
                    catch
                    {
                        return false;
                    }
                }
            }

        
    
}
