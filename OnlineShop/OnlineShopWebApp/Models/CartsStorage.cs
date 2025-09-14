
namespace OnlineShopWebApp.Models
{
    public static class CartsStorage
    {
        private static List<Cart> _carts = new List<Cart>
        {
            new Cart ()
        };
        
        public static Cart? GetById(string userID)
        { 
            return _carts.FirstOrDefault(cart => cart.UserId == userID);
        }

        public static void Add(Product product, string userId)
        {
            var cartExists = GetById(userId);
            if (cartExists == null)
            {
                cartExists = new Cart()
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Items = new List<CartItem>()
                    {
                        new CartItem()
                        {
                            Id = Guid.NewGuid(),
                            Product = product,
                            Quantity = 1
                        }
                    }
                };
                _carts.Add(cartExists);
            }
            else
            { 
                var cartItem = cartExists.Items.FirstOrDefault(item => item.Product.Id == product.Id);
                cartExists.Items.Add(cartItem);
            }

        }
    }
}
