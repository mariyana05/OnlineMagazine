using OnlineShop.Db.Models;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Helpers
{
    public class Mapping
    {
        public static List<ProductViewModel> ToProductViewModel(List<Product> products)
        {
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
            return productsViewModel;
        }
    }
}
