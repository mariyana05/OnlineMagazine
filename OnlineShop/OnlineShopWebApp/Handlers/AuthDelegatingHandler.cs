using OnlineShopWebApp.Interface;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace OnlineShopWebApp.Handlers
{
    public class AuthDelegatingHandler : DelegatingHandler
    {
        private readonly ITokenService _tokenService;
        private readonly ILogger<AuthDelegatingHandler> _logger; // ✅ Добавляем logger

        public AuthDelegatingHandler(ITokenService tokenService, ILogger<AuthDelegatingHandler> logger)
        {
            _tokenService = tokenService;
            _logger = logger;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            try
            {
                var token = await _tokenService.GetOrRefreshTokenAsync();
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                return await base.SendAsync(request, cancellationToken);
            }
            catch (TaskCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // ✅ Клиент отменил запрос — НЕ логируем как ошибку
                _logger.LogDebug("API request canceled by client during token refresh");
                throw; // Передаем дальше (нормальное поведение)
            }
            catch (HttpRequestException ex)
            {
                // ✅ Сетевые ошибки токена
                _logger.LogWarning(ex, "Token refresh failed, request may fail");
                // Продолжаем без токена или кидаем дальше
                return await base.SendAsync(request, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in AuthDelegatingHandler");
                throw;
            }
        }
    }
}
