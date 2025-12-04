using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IApiService _apiService;

        public ReviewService(IApiService apiService)
        {
            _apiService = apiService;
        }       

        public async Task<List<ReviewResponse>> GetFeedbacksByProductIdAsync(int productId)
        {
            return await _apiService.GetAsync<List<ReviewResponse>>($"/Review/GetFeedbacksByProductId?id={productId}") ?? new List<ReviewResponse>();
        }
        public async Task<List<ReviewResponse>> GetReviewAsync(int feedbackId, int productId)
        {
            return await _apiService.GetAsync<List<ReviewResponse>>(
                $"/Review/GetReview?feedbackId={feedbackId}&productId={productId}") ?? new List<ReviewResponse>();
        }
        public async Task<bool> AddReviewAsync(ReviewDto review)
        {
            var response = await _apiService.PostAsync("/Review/CreateFeedback", review);
            return response.IsSuccessStatusCode;
        }
        public async Task<bool> DeleteReviewAsync(int reviewId)
        {
            var response = await _apiService.DeleteAsync($"/Review/DeleteReview?id={reviewId}");
            return response.IsSuccessStatusCode;
        }
    }
}