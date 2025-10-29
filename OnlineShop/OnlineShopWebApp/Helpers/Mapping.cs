using OnlineShop.Db.Models;
using OnlineShopWebApp.Models;
namespace OnlineShopWebApp.Helpers
{
    public static class Mapping
    {
        public static List<ProductViewModel> ToProductViewModels(this List<Product> products)
        {
            var productsViewModel = new List<ProductViewModel>();
            foreach (var product in products)
            {
                productsViewModel.Add(ToProductViewModel(product));
            }
            return productsViewModel;
        }
        public static ProductViewModel ToProductViewModel(this Product product)
        {
            return new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Cost = product.Cost,
                Description = product.Description,
                PhotoPath = product.PhotoPath,
            };
        }
        public static CartViewModel ToCartViewModel(this Cart cart)
        {
            if (cart == null)
            {
                return null;
            }
            return new CartViewModel
            {
                Id = cart.Id,
                UserId = cart.UserId,
                Items = ToCartItemViewModels(cart.Items)
            };
        }
        private static List<CartItemViewModel> ToCartItemViewModels(this List<CartItem> cartDbItems)
        {
            var cartItems = new List<CartItemViewModel>();
            foreach (var cartDbItem in cartDbItems)
            {
                var cartItem = new CartItemViewModel
                {
                    Id = cartDbItem.Id,
                    Quantity = cartDbItem.Quantity,
                    Product = ToProductViewModel(cartDbItem.Product)
                };
                cartItems.Add(cartItem);
            }
            return cartItems;
        }
        public static Cart ToCartDbModel(this CartViewModel cartViewModel)
        {
            if (cartViewModel == null)
            {
                return null;
            }
            return new Cart
            {
                Id = cartViewModel.Id,
                UserId = cartViewModel.UserId,
                Items = ToCartItemDbModels(cartViewModel.Items)
            };
        }
        private static List<CartItem> ToCartItemDbModels(this List<CartItemViewModel> cartViewModelItems)
        {
            var cartDbItems = new List<CartItem>();
            foreach (var cartViewModelItem in cartViewModelItems)
            {
                var cartDbItem = new CartItem
                {
                    Id = cartViewModelItem.Id,
                    Quantity = cartViewModelItem.Quantity,
                    Product = ToProductDbModel(cartViewModelItem.Product)
                };
                cartDbItems.Add(cartDbItem);
            }
            return cartDbItems;
        }
        public static Product ToProductDbModel(this ProductViewModel productViewModel)
        {
            return new Product
            {
                Name = productViewModel.Name,
                Cost = productViewModel.Cost,
                Description = productViewModel.Description,
                PhotoPath = productViewModel.PhotoPath,
            };
        }
        public static Order ToOrderDbModel(this OrderViewModel orderViewModel)
        {
            return new Order
            {
                UserId = orderViewModel.UserId,
                Items = orderViewModel.Items.ToCartItemDbModels()               
            };
        }
        public static OrderViewModel ToOrderViewModelModel(this Order orderDbModel)
        {
            return new OrderViewModel
            {
                UserId = orderDbModel.UserId,
                Items = orderDbModel.Items.ToCartItemViewModels()
            };
        }
    }


}
