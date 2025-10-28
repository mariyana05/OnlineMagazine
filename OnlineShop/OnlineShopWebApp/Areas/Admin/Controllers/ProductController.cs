using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;


namespace OnlineShopWebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IProductsStorage _productsStorage;
        public ProductController(IProductsStorage productsStorage)
        {
            _productsStorage = productsStorage;
        }
        public IActionResult Index()
        {
            var products = _productsStorage.GetAll();            
           
            return View(products.ToProductViewModels());            
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(ProductViewModel productViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(productViewModel);
            }
            var productDb = productViewModel.ToProductDbModel();           
            _productsStorage.Add(productDb);
            return RedirectToAction(nameof(Index));
        }
       

        [HttpPost] 
        public IActionResult Delete(Guid id)
        {
            _productsStorage.Delete(id);
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Update(Guid id)
        {
            var product = _productsStorage.GetById(id);
            var productViewModel = product.ToProductViewModel();            
            return View(productViewModel);
        }
        [HttpPost]
        public IActionResult Update(ProductViewModel productViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(productViewModel);
            }
            var productDb = productViewModel.ToProductDbModel();            
            _productsStorage.Update(productDb);
            return RedirectToAction(nameof(Index));
        }
    }
}
