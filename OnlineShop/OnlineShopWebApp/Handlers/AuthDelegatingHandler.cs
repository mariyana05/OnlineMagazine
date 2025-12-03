using OnlineShopWebApp.Interface;
using System.Net.Http.Headers;

namespace OnlineShopWebApp.Handlers
{
    public class AuthDelegatingHandler : DelegatingHandler
    {
        private readonly IAuthService _authService;

        public AuthDelegatingHandler(IAuthService authService)
        {
            _authService = authService;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = await _authService.GetOrRefreshTokenAsync();
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
