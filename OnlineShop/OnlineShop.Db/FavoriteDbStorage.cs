using Microsoft.EntityFrameworkCore;
using OnlineShop.Db.Models;
using System.Collections.Generic;
using System.Linq;

namespace OnlineShop.Db
{
    public class FavoriteDbStorage : IFavoriteStorage
    {
        private readonly DatabaseContext _databaseContext;
        public FavoriteDbStorage(DatabaseContext databaseContext)
        {
            _databaseContext = databaseContext;
        }
        public Favorite GetById(string userId)
        {
            return _databaseContext.Favorites
                .Include(x => x.Products)
                .FirstOrDefault(x => x.UserId == userId);
        }
        public void Add(Product product, string userId)
        {
            var favoriteExists = _databaseContext.Favorites
                .Include(f => f.Products)
                .FirstOrDefault(x => x.UserId == userId);
            if (favoriteExists == null)
            {
                _databaseContext.Favorites.Add(new Favorite()
                {
                    UserId = userId,
                    Products = new List<Product>() { product }
                });
            }
            else
            {
                bool productExists = favoriteExists.Products
                    .Any(p => p.Id == product.Id);
                if (!productExists)
                {
                    favoriteExists.Products.Add(product);
                }
            }
            _databaseContext.SaveChanges();
        }
        public void Clear(string userId)
        {
            var favoriteExists = _databaseContext.Favorites
                .Include (f => f.Products)
                .FirstOrDefault(x => x.UserId == userId);
            if (favoriteExists != null)
            {
                _databaseContext.Favorites.RemoveRange(favoriteExists);
                _databaseContext.SaveChanges();
            }
        }
        public void Delete(int productId, string userId)
        {
            var existingFavorite = _databaseContext.Favorites
                .Include(f => f.Products)
                .FirstOrDefault(x => x.UserId == userId);
            var productExists = existingFavorite.Products
                 .FirstOrDefault(p => p.Id == productId);
            if (productExists != null)
            {
                existingFavorite.Products.Remove(productExists);
                _databaseContext.SaveChanges();
            }
        }
    }
}
