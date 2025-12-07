using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IReviewService
    {
        Task<List<Feedback>> GetFeedbacksByProductIdAsync(int productId);
        Task<List<Feedback>> GetReviewAsync(int feedbackId, int productId);
        Task<bool> AddReviewAsync(AddReviewViewModel addReview);

    }
}
