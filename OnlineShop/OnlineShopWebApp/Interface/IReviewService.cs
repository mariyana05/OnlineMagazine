using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IReviewService
    {
        Task<List<ReviewResponse>> GetFeedbacksByProductIdAsync(int productId);
        Task<List<ReviewResponse>> GetReviewAsync(int feedbackId, int productId);
        Task<bool> AddReviewAsync(ReviewDto review);

    }
}
