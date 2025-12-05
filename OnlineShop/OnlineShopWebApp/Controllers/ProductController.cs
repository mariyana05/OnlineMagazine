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
        private readonly IApiService _apiService;

        public ProductController(IProductsStorage productsStorage, IReviewService reviewService, IApiService apiService)
        {
            _productsStorage = productsStorage;
            _reviewService = reviewService;
            _apiService = apiService;
        }

        public async Task<IActionResult> Index(int id)
        {
            var product = _productsStorage.GetById(id);
            if (product == null) return NotFound();

            var reviews = await _reviewService.GetFeedbacksByProductIdAsync(id); // ← await + Async!
                       
            var model = product.ToProductViewModel();
            model.Reviews = reviews;

            ViewBag.AverageRating = reviews.Any() ? (decimal)reviews.Average(r => r.Grade) : 0m;
            return View(model);
        }

        [HttpGet("{id}/reviews")]
        public async Task<ActionResult<List<Feedback>>> GetReviews(int id, [FromQuery] int feedbackId)
        {
            var reviews = await _reviewService.GetReviewAsync(feedbackId, id);
            return Ok(reviews);
        }

        [HttpPost]
        public async Task<IActionResult> Index(int id, ProductViewModel model)
        {
            if (ModelState.IsValid && model.ReviewModel.Rating > 0)
            {
                // Отправляем на API через сервис
                var apiResponse = await _apiService.PostAsync("/Review/CreateFeedback", model.ReviewModel);

                if (apiResponse.IsSuccessStatusCode)
                {
                    TempData["ReviewSuccess"] = "✅ Отзыв успешно отправлен!";
                    return RedirectToAction("Index", new { id });
                }

                ModelState.AddModelError("", "❌ Ошибка отправки отзыва на сервер");
            }

            // При ошибке или GET — перезагружаем страницу
            var product = _productsStorage.GetById(id);
            if (product == null) return NotFound();

            var reviews = await _reviewService.GetFeedbacksByProductIdAsync(id);
            model = product.ToProductViewModel();
            model.Reviews = reviews;
            ViewBag.AverageRating = reviews.Any() ? (decimal)reviews.Average(r => r.Grade) : 0m;

            return View(model);
        }
    }
}




