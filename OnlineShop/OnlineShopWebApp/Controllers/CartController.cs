using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;
using OnlineShopWebApp.Interface;
using OnlineShop.Db;
using OnlineShop.Db.Models;


namespace OnlineShopWebApp.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductsStorage _productsStorage;
        private readonly OnlineShop.Db.Models.ICartsStorage _cartsStorage;
        private readonly IUsersStorage _usersStorage;

        public CartController(IProductsStorage productsStorage, OnlineShop.Db.Models.ICartsStorage cartsStorage, IUsersStorage usersStorage)
        {
            _productsStorage = productsStorage;
            _cartsStorage = cartsStorage;
            _usersStorage = usersStorage;
        }
         
        public IActionResult Index()
        {                      
            var cart = _cartsStorage.GetById(Constants.UserId);           
            return View(cart);
        }

        public IActionResult Add(Guid productId)
        {
            var product = _productsStorage.GetById(productId);
            if (product != null)
            {
                //_cartsStorage.Add(product, Constants.UserId);
            }
            return RedirectToAction(nameof(Index));
        }
       
        public IActionResult Reduce(Guid productId)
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
