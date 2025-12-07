using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IApiService _apiService;
        private readonly IHttpClientFactory _httpClientFactory;

        public ReviewService(IApiService apiService, IHttpClientFactory httpClientFactory)
        {
            _apiService = apiService;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<List<Feedback>> GetFeedbacksByProductIdAsync(int productId)
        {
            var unauthClient = _httpClientFactory.CreateClient("UnauthenticatedClient");
            var feedbacks = await unauthClient.GetFromJsonAsync<List<Feedback>>($"/Review/GetFeedbacksByProductId?id={productId}")
                           ?? new List<Feedback>();
            return feedbacks;
        }
        public async Task<List<Feedback>> GetReviewAsync(int feedbackId, int productId)
        {
            return await _apiService.GetAsync<List<Feedback>>(
                $"/Review/GetReview?feedbackId={feedbackId}&productId={productId}") ?? new List<Feedback>();
        }
        public async Task<bool> AddReviewAsync(AddReviewViewModel addReview)
        {
            var response = await _apiService.PostAsync("/Review/CreateFeedback", addReview);
            return response.IsSuccessStatusCode;
        }
        public async Task<bool> DeleteReviewAsync(int reviewId)
        {
            var response = await _apiService.DeleteAsync($"/Review/DeleteReview?id={reviewId}");
            return response.IsSuccessStatusCode;
        }
    }
}