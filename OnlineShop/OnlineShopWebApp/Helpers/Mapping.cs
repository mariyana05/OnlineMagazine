using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Helpers
{
    public static class Mapping
    {
        public static FavoriteViewModel ToFavoriteViewModel(this Favorite favorite)
        {
            if (favorite == null)
            {
                return null;
            }
            return new FavoriteViewModel
            {
                Id = favorite.Id,
                UserId = favorite.UserId,
                Items = ToFavoriteItemsViewModel(favorite.Items)
            };
        }
        private static List<FavoriteItemViewModel> ToFavoriteItemsViewModel(List<FavoriteItem> favoriteItems)
        {
            var favoriteItemsViewModel = new List<FavoriteItemViewModel>();
            foreach(var favoriteItem in favoriteItems)
            {
                favoriteItemsViewModel.Add(new FavoriteItemViewModel
                {
                    FavoriteId = favoriteItem.FavoriteId,
                    Product = favoriteItem.Product.ToProductViewModel()
                });                
            }
            return favoriteItemsViewModel;
        }

        public static Favorite ToFavoriteDbModel(this FavoriteViewModel favoriteViewModel)
        {
            if (favoriteViewModel == null)
            {
                return null;
            }
            return new Favorite
            {
                Id = favoriteViewModel.Id,
                UserId = favoriteViewModel.UserId,
                Items = ToFavoriteProductsDb(favoriteViewModel.Items)
            };
        }         
        private static List<FavoriteItem> ToFavoriteProductsDb(List<FavoriteItemViewModel> favoriteProductsViewModel)
        {
            var favoriteProductsDb = new List<FavoriteItem>();
            foreach (var favoriteProductViewModel in favoriteProductsViewModel)
            {
                favoriteProductsDb.Add(new FavoriteItem
                {
                    FavoriteId = favoriteProductViewModel.FavoriteId,
                    Product = favoriteProductViewModel.Product.ToProductDbModel()
                });
            }
            return favoriteProductsDb;
        }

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
                Reviews = new List<Feedback>(),           
                AverageRating = 0m,                       
                AddReview = new AddReviewViewModel(),    
                IsPendingReview = false                   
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
        public static List<Product> ToProductsDb (this List<ProductViewModel> productViewModels)
        {
            var productsDb = new List<Product>();
            foreach (var productViewModel in productViewModels)
            {
                var productDb = productViewModel.ToProductDbModel();
                productsDb.Add(productDb);
            }            
            return productsDb.ToList();
        }
        public static Product ToProductDbModel(this ProductViewModel productViewModel)
        {
            return new Product
            {
                Id = productViewModel.Id,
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
                Items = orderViewModel.Items.ToCartItemDbModels(),
                DeliveryUser = orderViewModel.DeliveryUser.ToDeliveryUserDbModel()
            };
        }
        public static List<Order> ToOrderDbModels(this List<OrderViewModel> orderViewModels)
        {
            var orderDbModels = new List<Order>();
            foreach (var orderViewModel in orderViewModels)
            {
                var orderDb = new Order
                {
                    UserId = orderViewModel.UserId,
                    Items = orderViewModel.Items.ToCartItemDbModels()
                };
                orderDbModels.Add(orderDb);
            }
            return orderDbModels;
        }
        public static List<OrderViewModel> ToOrderViewModels(this List<Order> orderDbModels)
        {
            var orderViewModels = new List<OrderViewModel>();
            foreach (var orderDbModel in orderDbModels)
            {
                var orderViewModel = orderDbModel.ToOrderViewModel();
                orderViewModels.Add(orderViewModel);
            }
            return orderViewModels;
        }
        public static OrderViewModel ToOrderViewModel(this Order orderDbModel)
        {
            return new OrderViewModel
            {
                Id = orderDbModel.Id,
                UserId = orderDbModel.UserId,
                Items = orderDbModel.Items.ToCartItemViewModels(),
                DeliveryUser = orderDbModel.DeliveryUser.ToDeliveryUserViewModelModel(),
                CreationDateTime = orderDbModel.CreationDateTime,
                Status = (OrderStatusViewModel)(int)orderDbModel.Status
            };
        }
        public static DeliveryUser ToDeliveryUserDbModel(this DeliveryUserViewModel deliveryUserViewModel)
        {
            return new DeliveryUser
            {
                Id = deliveryUserViewModel.Id,
                Name = deliveryUserViewModel.Name,
                SurName = deliveryUserViewModel.SurName,
                Address = deliveryUserViewModel.Address,
                Phone = deliveryUserViewModel.Phone,
                Comment = deliveryUserViewModel.Comment,
                Date = deliveryUserViewModel.Date
            };
        }
        public static DeliveryUserViewModel ToDeliveryUserViewModelModel(this DeliveryUser deliveryUserDbModel)
        {
            return new DeliveryUserViewModel
            {
                Id = deliveryUserDbModel.Id,
                Name = deliveryUserDbModel.Name,
                SurName = deliveryUserDbModel.SurName,
                Address = deliveryUserDbModel.Address,
                Phone = deliveryUserDbModel.Phone,
                Comment = deliveryUserDbModel.Comment,
                Date = deliveryUserDbModel.Date
            };
        }
        public static List<UserViewModel> ToUsersViewModels(this List<User> usersDb)
        {
            var usersViewModel = new List<UserViewModel>();
            foreach (var userDb in usersDb)
            {
                usersViewModel.Add(ToUserViewModel(userDb));
            }
            return usersViewModel;
        }
        public static UserViewModel ToUserViewModel(this User userDb, string role = null)
        {            
            return new UserViewModel
            {
                Id = userDb.Id,
                Login = userDb.UserName,
                SurName = userDb.SurName,
                Name = userDb.Name,
                PhoneNumber = userDb.PhoneNumber,
                RegistrationDateTime = userDb.RegistrationDateTime,
                Role = role,
                Password = userDb.PasswordHash
            };
        }
        public static List<SelectListItem> GetRolesDropdownItems(this IEnumerable<IdentityRole> roles)
        {
            return roles.Select(r => new SelectListItem
            {
                Value = r.Name,
                Text = r.Name
            }).ToList();
        }
    }

}
