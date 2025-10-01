using OnlineShopWebApp.Interface;

namespace OnlineShopWebApp.Models
{
    public class InMemoryFavoritesStorage : IFavoritesStorage
    {
        private static List<Favorite> _favorites = new List<Favorite>();
        public Favorite? GetById(string userId)
        {
            return _favorites.FirstOrDefault(favorite => favorite.UserId == userId);
        }
        public void Add(Product product, string userId)
        {
           var favoriteExists = GetById(userId);
            if (favoriteExists == null)
            {
                new Favorite()
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Items = new List<Product> 
                    {
                        product 
                    }

                };
                _favorites.Add(favoriteExists);
            }
            else
            {
                var existinigFavoriteItem = favoriteExists.Items.FirstOrDefault(x => x.Id == product.Id);
                if (existinigFavoriteItem == null)
                {
                    favoriteExists.Items.Add(product);
                }
            }
        }
        public void Clear(string userId)
        {
            var favoriteExists = GetById(userId);
            if (favoriteExists != null)
            {
                _favorites.Remove(favoriteExists);
            }
        }

        public void Delete(string userId, int productId)
        {
            var existingFavorite = GetById(userId);
            var existingFavoriteItem = existingFavorite.Items.FirstOrDefault(x => x.Id == productId);
            if (existingFavoriteItem != null)
            {
                existingFavorite?.Items.Remove(existingFavoriteItem);
            }
           
        }
    }
}
