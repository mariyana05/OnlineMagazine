using OnlineShopWebApp.Interface;
using System.Net.Http.Headers;

namespace OnlineShopWebApp.Handlers
{
    public class AuthDelegatingHandler : DelegatingHandler
    {
        private readonly ITokenService _tokenService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthDelegatingHandler(ITokenService tokenService, 
            IHttpContextAccessor httpContextAccessor)
        {
            _tokenService = tokenService;
            _httpContextAccessor = httpContextAccessor;
        }
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var user = _httpContextAccessor.HttpContext?.User;            
            var token = await _tokenService.GetOrRefreshTokenAsync(user);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
