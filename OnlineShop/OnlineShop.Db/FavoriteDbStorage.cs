

using OnlineShop.Db.Models;

namespace OnlineShop.Db
{
    public class FavoriteDbStorage : IFavoritesStorage
    {
        private static List<FavoriteViewModel> _favorites = new List<FavoriteViewModel>();
        public FavoriteViewModel? GetById(string userId)
        {
            return _favorites.FirstOrDefault(x => x.UserId == userId);
        }
        public void Add(ProductViewModel product, string userId)
        {
            var favoriteExists = GetById(userId);
            if (favoriteExists == null)
            {
                var favorite = new FavoriteViewModel()
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Items = new List<ProductViewModel> { product }
                };
                _favorites.Add(favorite);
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

        public void Delete(int productId, string userId)
        {
            var existingFavorite = GetById(userId);
            var existingFavoriteItem = existingFavorite.Items.FirstOrDefault(x => x.Id == productId);
            if (existingFavoriteItem != null)
            {
                existingFavorite?.Items.Remove(existingFavoriteItem);
            }
           
        }

        Favorite IFavoritesStorage.GetById(string userId)
        {
            throw new System.NotImplementedException();
        }

        public void Add(Product product, string userId)
        {
            throw new System.NotImplementedException();
        }
    }
}
