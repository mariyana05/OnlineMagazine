using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;

public class TokenService : ITokenService
{
    private readonly HttpClient _httpClientUnauthenticated;
    private readonly ILogger<TokenService> _logger;
    private string? _cachedToken;
    private readonly CancellationTokenSource _cancellationTokenSource = new();

    public TokenService(HttpClient httpClient, ILogger<TokenService> logger)
    {
        _httpClientUnauthenticated = httpClient;
        _logger = logger;
    }

    public async Task<string> LoginAsync()
    {
        try
        {
            var loginData = new { UserName = "admin", Password = "admin" };
            var response = await _httpClientUnauthenticated.PostAsJsonAsync("api/authentication/login", loginData);
            response.EnsureSuccessStatusCode();

            var tokenResponse = await response.Content.ReadFromJsonAsync<JWTTokenResponse>();
            _cachedToken = tokenResponse!.Token;
            return _cachedToken;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login failed");
            throw;
        }
    }
    public async Task<string> GetOrRefreshTokenAsync()
    {
        
        try
        {
            // Если кэш есть - возвращаем сразу
            if (!string.IsNullOrEmpty(_cachedToken))
                return _cachedToken;

            // Получаем новый токен
            var response = await _httpClientUnauthenticated.GetStringAsync("api/auth/token");
            _cachedToken = response;
            return _cachedToken;
        }
        catch (TaskCanceledException) when (_cancellationTokenSource.Token.IsCancellationRequested)
        {
            _logger.LogDebug("Token request was canceled by client");
            return _cachedToken ?? "";
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Token request failed, using cached");
            return _cachedToken ?? "";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in GetOrRefreshToken");
            return _cachedToken ?? "";
        }
    }

    public async Task<bool> IsTokenValidAsync(string? token)
    {
        if (string.IsNullOrEmpty(token))
            return false;

        try
        {
            var content = new { Token = token };
            var response = await _httpClientUnauthenticated.PostAsJsonAsync("api/authentication/validate", content);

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

    public void Dispose()
    {
        _cancellationTokenSource?.Dispose();
    }
}