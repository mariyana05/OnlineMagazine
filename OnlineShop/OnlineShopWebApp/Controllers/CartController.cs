using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;
using OnlineShopWebApp.Interface;


namespace OnlineShopWebApp.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductsStorage _productsStorage;
        private readonly ICartsStorage _cartsStorage;

        public CartController(IProductsStorage productsStorage, ICartsStorage cartsStorage)
        {
            _productsStorage = productsStorage;
            _cartsStorage = cartsStorage;
        }
        
        public IActionResult Index()
        {
            var cart = _cartsStorage.GetById(Constants.UserId);
            return View(cart);
        }

        public IActionResult Add(int productId)
        {
            var product = _productsStorage.GetById(productId);
            if (product != null)
            {
                _cartsStorage.Add(product, Constants.UserId);
            }
            return RedirectToAction(nameof(Index));
        }
        //public IActionResult Increase(int productId)
        //{
        //    _cartsStorage.Increase(productId, Constants.UserId);        

        //    return RedirectToAction(nameof(Index));
        //}
        public IActionResult Reduce(int productId)
        {
            _cartsStorage.Reduce(productId, Constants.UserId);

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Clear()
        {
            _cartsStorage.Clear(Constants.UserId);
            return RedirectToAction(nameof(Index));
        }
        
    }
}
