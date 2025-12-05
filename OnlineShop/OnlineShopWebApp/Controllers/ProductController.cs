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
        public async Task<IActionResult> Index(int id, ProductViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                // Игнорируем ошибки продукта, проверяем только отзыв
                ModelState.Remove(nameof(viewModel.Name));
                ModelState.Remove(nameof(viewModel.Cost));

                if (viewModel.AddReview.Rating > 0 &&
                    !string.IsNullOrWhiteSpace(viewModel.AddReview.Text))
                {
                    // Отправляем отзыв
                    viewModel.AddReview.ProductId = id;
                    var apiResponse = await _apiService.PostAsync("/Review/CreateFeedback", viewModel.AddReview);

                    if (apiResponse.IsSuccessStatusCode)
                    {
                        TempData["ReviewSuccess"] = "Отзыв успешно отправлен!";
                        return RedirectToAction("Index", new { id });
                    }
                }
            }

            // При ошибке загружаем полную модель
            var product = _productsStorage.GetById(id);
            if (product == null) return NotFound();

            var fullViewModel = product.ToProductViewModel();
            fullViewModel.Reviews = await _reviewService.GetFeedbacksByProductIdAsync(id);
            fullViewModel.AverageRating = fullViewModel.Reviews.Any()
                ? (decimal)fullViewModel.Reviews.Average(r => r.Grade) : 0m;

            fullViewModel.AddReview = viewModel.AddReview; // Сохраняем введенное

            return View(fullViewModel);
        }
    }
}





