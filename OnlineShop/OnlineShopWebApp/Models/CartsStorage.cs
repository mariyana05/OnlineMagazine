
namespace OnlineShopWebApp.Models
{
    public static class CartsStorage
    {
        private static List<Cart> _carts = new List<Cart>
        {
            new Cart ("user1", new List<CartItem>()),
            new Cart ("user2", new List<CartItem>()),
            new Cart ("user3", new List<CartItem>())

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
                cartExists = new Cart("user4", new List<CartItem>())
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
                if (cartItem != null)
                { 
                    cartItem.Quantity += 1;
                }
                else
                {
                    cartExists.Items.Add(new CartItem
                    {
                        Id = Guid.NewGuid(),
                        Product = product,
                        Quantity = 1
                    });
                }
                    
            }

        }
    }
}
