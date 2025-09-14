
namespace OnlineShopWebApp.Models
{
    public static class CartsStorage
    {
        private static List<Cart> _carts = new List<Cart>();
        
        public static Cart? GetById(string userID)
        { 
            return _carts.FirstOrDefault(cart => cart.UserId == userID);
        }

        public static void Add(Product product, string userId)
        {
            throw new NotImplementedException();
        }
    }
}
