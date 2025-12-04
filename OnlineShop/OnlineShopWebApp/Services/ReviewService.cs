using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Services
{
    public class ReviewService : IReviewService
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public ReviewService(HttpClient httpClient, IAuthService authService)
        {
            _httpClient = httpClient;
            _authService = authService;
        }

        public List<ReviewResponse> GetFeedbacksByProductId(int productId)
        {
            return GetFeedbacksByProductIdAsync(productId).Result;
        }

        public async Task<List<ReviewResponse>> GetFeedbacksByProductIdAsync(int productId)
        {
            var token = await _authService.GetOrRefreshTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new("Bearer", token);
            var response = await _httpClient.GetAsync($"/api/reviews/product/{productId}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<ReviewResponse>>() ?? new();
        }

        public async Task<List<ReviewResponse>> GetReviewsAsync(int productId, int page = 1, int pageSize = 10)
        {
            var token = await _authService.GetOrRefreshTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new("Bearer", token);
            var response = await _httpClient.GetAsync($"/Review/GetFeedbacksByProductId?id={productId}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<ReviewResponse>>() ?? [];
        }
        public async Task<bool> AddReviewAsync(ReviewDto review)
        {
            var token = await _authService.GetOrRefreshTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new("Bearer", token);
            var response = await _httpClient.PostAsJsonAsync("/api/reviews", review);
            return response.IsSuccessStatusCode;
        }
    }
}