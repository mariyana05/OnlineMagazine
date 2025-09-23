
namespace OnlineShopWebApp.Models
{
    public interface ICartsStorage
    {
        void Add(Product product, string userId);
        void Clear(string userId);
        Cart? GetById(string userId);
        void Increase(int productId, string userId);
        void Reduce(int productId, string userId);
    }

    public class InMemoryCartsStorage : ICartsStorage
    {
        private List<Cart> _carts = new List<Cart> { };

        public Cart? GetById(string userId)
        {
            return _carts.FirstOrDefault(cart => cart.UserId == userId);
        }
        public void Add(Product product, string userId)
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
        public void Increase(int productId, string userId)
        {
            var cartExists = GetById(userId);
            var cartItem = cartExists.Items.FirstOrDefault(item => item.Product.Id == productId);
            cartItem.Quantity +=1;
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
