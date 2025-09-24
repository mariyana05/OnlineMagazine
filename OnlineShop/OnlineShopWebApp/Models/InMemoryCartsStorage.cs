using OnlineShopWebApp.Interface;
namespace OnlineShopWebApp.Models
{    
    public class InMemoryCartsStorage : ICartsStorage
    {
        private List<Cart> _carts = new List<Cart> { };

        public Cart? GetById(int userId)
        {
            return _carts.FirstOrDefault(cart => cart.User.Id == userId);
        }
        public void Add(Product product, User user)
        {
            var cartExists = GetById(user.Id);
            if (cartExists == null)
            {
                cartExists = new Cart()
                {
                    Id = Guid.NewGuid(),
                    User = new User (Id = 1)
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
       
        public void Reduce(int productId, string userId)
        {
            var cartExists = GetById(userId);
            var cartItem = cartExists.Items.FirstOrDefault(item => item.Product.Id == productId);
            cartItem.Quantity -= 1;
            if (cartItem.Quantity <= 0)
            {
                cartExists.Items.Remove(cartItem);
            }
        }
        public void Clear(string userId)
        {
            var cartExists = GetById(userId);
            cartExists.Items.Clear();
        }

    }
}
