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

        public IActionResult Index(int id)
        {
            var product = _productsStorage.GetById(id);
            if (product == null) return NotFound();

            var feedbacks = _reviewService.GetFeedbacksByProductId(id); // ✅ СИНХРОННЫЙ!

            var model = product.ToProductViewModel();
            model.Reviews = feedbacks;

            ViewBag.AverageRating = feedbacks.Any() ? feedbacks.Average(r => r.Rating) : 0;
            return View(model);
        }

        // API методы (уберите [FromServices] - уже в конструкторе)
        [HttpGet("{id}/reviews")]
        public async Task<ActionResult<List<ReviewResponse>>> GetReviews(int id)
        {
            var reviews = await _reviewService.GetReviewsAsync(id);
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

