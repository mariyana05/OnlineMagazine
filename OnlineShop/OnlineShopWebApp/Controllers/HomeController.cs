using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductsStorage _productsStorage;
        public HomeController(IProductsStorage productsStorage) 
        { 
            _productsStorage = productsStorage;
        }               
        public IActionResult Index()
        {
            var products = _productsStorage.GetAll();
            var productsViewModel = new List<ProductViewModel>();
            foreach (var product in products)
            {
                var productViewModel = new ProductViewModel
                {
                    Id = product.Id,
                    Name = product.Name,
                    Cost = product.Cost,
                    Description = product.Description,
                    PhotoPath = product.PhotoPath,
                };
                productsViewModel.Add(productViewModel);       

            }
            return View(productsViewModel);            
        }
        public IActionResult Search(string query)
        {
            if (query == null)
            {
                return View();
            }

            var products = _productsStorage.Search(query);

            return View(products);
        }
    }
}
