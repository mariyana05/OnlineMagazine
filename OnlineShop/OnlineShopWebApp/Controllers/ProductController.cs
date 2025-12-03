using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;

namespace OnlineShopWebApp.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductsStorage _productsStorage;
        private readonly IReviewService _reviewService; 

        public ProductController(IProductsStorage productsStorage, IReviewService reviewService)
        {
            _productsStorage = productsStorage;
            _reviewService = reviewService; // ← ИНИЦИАЛИЗИРОВАТЬ
        }
        //public IActionResult Index(int id)
        //{
        //    var product = _productsStorage.GetById(id);

        //    return View(product.ToProductViewModel());
        //}
        public async Task<IActionResult> Index(int id)
        {
            var product = _productsStorage.GetById(id);
            var feedbacks = await _reviewService.GetFeedbacksByProductIdAsync(id); // Токен добавится автоматически!

            var model = product.ToProductViewModel();
            model.Feedbacks = feedbacks;
            return View(model);
        }



    }
}
