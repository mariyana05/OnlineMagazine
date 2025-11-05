using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;
using OnlineShopWebApp.Models;


namespace OnlineShopWebApp.Areas.Admin.Controllers
{
    [Area(Constants.AdminRoleName)]
    [Authorize(Roles = Constants.AdminRoleName)]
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
        public IActionResult Delete(int id)
        {
            _productsStorage.Delete(id);
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Update(int id)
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
