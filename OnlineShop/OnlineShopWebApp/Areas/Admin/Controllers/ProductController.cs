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
           
            return View(Mapping.ToProductViewModels(products));            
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
            var productDb = Mapping.ToProductDbModel(productViewModel);
            //var productDb = new Product
            //{
            //    Name = product.Name,
            //    Cost = product.Cost,
            //    Description = product.Description,
            //};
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
            var productViewModel = new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Cost = product.Cost,
                Description = product.Description,
                PhotoPath = product.PhotoPath,
            };
            return View(productViewModel);
        }
        [HttpPost]
        public IActionResult Update(ProductViewModel productViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(productViewModel);
            }
            var productDb = new Product
            {
                Id = productViewModel.Id,
                Name = productViewModel.Name,
                Cost = productViewModel.Cost,
                Description = productViewModel.Description,
            };
            _productsStorage.Update(productDb);
            return RedirectToAction(nameof(Index));
        }
    }
}
