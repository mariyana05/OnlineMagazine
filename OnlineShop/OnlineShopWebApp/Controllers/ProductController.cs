using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;
using OnlineShopWebApp.Services;
using System.Text.Json;
using System.Threading.Tasks;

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
            viewModel.AverageRating = viewModel.Reviews.Any()
                ? (decimal)viewModel.Reviews.Average(r => r.Grade) : 0m;

            // Восстанавливаем форму из TempData ТОЛЬКО если пользователь АВТОРИЗОВАН
            if (User.Identity.IsAuthenticated)
            {
                var pendingReviewJson = TempData["PendingReview"]?.ToString();
                if (!string.IsNullOrEmpty(pendingReviewJson))
                {
                    try
                    {
                        var pendingReview = JsonSerializer.Deserialize<AddReviewViewModel>(pendingReviewJson);
                        if (pendingReview != null)
                        {
                            pendingReview.ProductId = id;
                            viewModel.AddReview = pendingReview;
                            viewModel.IsPendingReview = true; // показываем уведомление
                        }
                    }
                    catch
                    {
                        // игнорируем некорректный JSON
                    }
                    TempData.Remove("PendingReview"); // очищаем после восстановления
                    TempData.Remove("ProductId");
                }
            }

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(int id, ProductViewModel viewModel)
        {
            if (id <= 0)
            {
                id = (int?)(TempData["ProductId"] ?? TempData.Peek("ProductId") ?? 0) ?? id;
            }
            if (!User.Identity.IsAuthenticated)
            {
               TempData["PendingReview"] = JsonSerializer.Serialize(viewModel.AddReview);
               TempData["ProductId"] = id;
                var returnUrl = $"/Product/Index?id={id}";
                return RedirectToAction("Index", "Account", new { returnUrl });               
            }            
            var addReview = viewModel.AddReview ?? new AddReviewViewModel();
            addReview.ProductId = id;

            if (string.IsNullOrWhiteSpace(addReview.Text) ||
                    addReview.Text.Length < 10 ||
                    addReview.Grade < 1 || addReview.Grade > 5)
            {
                ModelState.AddModelError("AddReview.Text", "Неверный отзыв");
                return await LoadFullViewModel(id, addReview);
            }
            var success = await _reviewService.AddReviewAsync(addReview);
            if (success)
            {
                TempData["ReviewSuccess"] = "Отзыв успешно отправлен!";
                return RedirectToAction("Index", new { id });
            }
            TempData["ReviewError"] = "Ошибка отправки отзыва. Попробуйте снова.";
            return await LoadFullViewModel(id, viewModel.AddReview);
        }
        private async Task<IActionResult> LoadFullViewModel(int id, AddReviewViewModel addReview)
        {
           var product = _productsStorage.GetById(id);
           if (product == null) return NotFound();
           var fullViewModel = product.ToProductViewModel();
            fullViewModel.Reviews = await _reviewService.GetFeedbacksByProductIdAsync(id);
            fullViewModel.AverageRating = fullViewModel.Reviews.Any()
                ? (decimal)fullViewModel.Reviews.Average(r => r.Grade) : 0m;
            fullViewModel.AddReview = addReview;
            return View(fullViewModel);

        }
    }
}





