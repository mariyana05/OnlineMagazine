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

        public ProductController(IProductsStorage productsStorage,
                               IReviewService reviewService,
                               IApiService apiService)
        {
            _productsStorage = productsStorage;
            _reviewService = reviewService;
            _apiService = apiService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int id)
        {
            var product = _productsStorage.GetById(id);
            if (product == null) return NotFound();

            var viewModel = product.ToProductViewModel();
            viewModel.Reviews = await _reviewService.GetFeedbacksByProductIdAsync(id);

            // ✅ В модель вместо ViewBag
            viewModel.AverageRating = viewModel.Reviews.Any()
                ? (decimal)viewModel.Reviews.Average(r => r.Grade)
                : 0m;

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Index(int id, AddReviewViewModel reviewModel)
        {
            if (ModelState.IsValid && reviewModel.Rating > 0)
            {
                reviewModel.ProductId = id;

                var apiResponse = await _apiService.PostAsync("/Review/CreateFeedback", reviewModel);

                if (apiResponse.IsSuccessStatusCode)
                {
                    TempData["ReviewSuccess"] = "✅ Отзыв успешно отправлен!";
                    return RedirectToAction("Index", new { id });
                }

                ModelState.AddModelError("", "❌ Ошибка отправки отзыва на сервер");
            }

            // При ошибке загружаем полную страницу
            var product = _productsStorage.GetById(id);
            if (product == null) return NotFound();

            var viewModel = product.ToProductViewModel();
            viewModel.Reviews = await _reviewService.GetFeedbacksByProductIdAsync(id);
            viewModel.AverageRating = viewModel.Reviews.Any()
                ? (decimal)viewModel.Reviews.Average(r => r.Grade)
                : 0m;

            // ✅ Переносим модель отзыва с ошибками валидации
            viewModel.AddReview = reviewModel;

            return View(viewModel);
        }
    }
}




