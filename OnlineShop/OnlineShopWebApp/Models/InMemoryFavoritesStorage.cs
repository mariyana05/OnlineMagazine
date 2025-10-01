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
                    Items = new List<FavoriteItem>()
                    {
                        new FavoriteItem()
                        {
                            Id = Guid.NewGuid(),
                            Product = product
                        }
                    }

                };
                _favorites.Add(favoriteExists);
            }
            else
            {
                bool alreadyInFavorites = favoriteExists.Items.Any(favorite =>  favorite.Product == product);
                if (!alreadyInFavorites)
                {
                    favoriteExists.Items.Add(new FavoriteItem 
                    { 
                        Id = Guid.NewGuid(), 
                        Product = product 
                    });
                }
            }
        }
        public void Clear(string userId)
        {
            var favoriteExists = GetById(userId);
            favoriteExists.Items.Clear();
        }
    }
}
