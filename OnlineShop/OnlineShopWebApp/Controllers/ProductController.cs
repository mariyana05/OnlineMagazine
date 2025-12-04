using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;
using OnlineShopWebApp.Services;

namespace OnlineShopWebApp.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductsStorage _productsStorage;
        private readonly IReviewService _reviewService;

        public ProductController(IProductsStorage productsStorage, IReviewService reviewService)
        {
            _productsStorage = productsStorage;
            _reviewService = reviewService;
        }

        public async Task<IActionResult> Index(int id)
        {
            var product = _productsStorage.GetById(id);
            if (product == null) return NotFound();

            var reviews = await _reviewService.GetFeedbacksByProductIdAsync(id); // ← await + Async!
                       
            var model = product.ToProductViewModel();
            model.Reviews = reviews;

            ViewBag.AverageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;
            return View(model);
        }

        [HttpGet("{id}/reviews")]
        public async Task<ActionResult<List<ReviewResponse>>> GetReviews(int id, [FromQuery] int feedbackId)
        {
            var reviews = await _reviewService.GetReviewAsync(feedbackId, id);
            return Ok(reviews);
        }

        [HttpPost("{id}/reviews")]
        public async Task<ActionResult> AddReview(int id, ReviewDto reviewDto)
        {
            reviewDto.ProductId = id;
            var success = await _reviewService.AddReviewAsync(reviewDto);
            return success ? Ok() : BadRequest("Ошибка отправки отзыва");
        }
    }


}

