using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IReviewService
    {
        Task<List<ReviewResponse>> GetReviewsAsync(int productId, int page = 1, int pageSize = 10);
        Task<bool> AddReviewAsync(ReviewDto review);
        List<ReviewResponse> GetFeedbacksByProductId(int productId);
        
    }
}
