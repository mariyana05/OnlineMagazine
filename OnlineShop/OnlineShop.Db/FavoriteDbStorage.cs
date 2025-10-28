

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
        public List<Product> GetById(string userId)
        {
            return _databaseContext.Favorites
                .Where(x => x.UserId == userId)
                .Include(x => x.Product)
                .Select(x => x.Product)
                .ToList();                
        }
        public void Add(Product product, string userId)
        {
            var favoriteExists = _databaseContext.Favorites
                .FirstOrDefault(x => x.UserId == userId && x.Product.Id == product.Id);
            if (favoriteExists == null)
            {                
                _databaseContext.Favorites.Add(new Favorite()
                {
                    UserId = userId,
                    Product = product
                });
                _databaseContext.SaveChanges();
            }           
        }
        public void Clear(string userId)
        {
            var favoriteExists = _databaseContext.Favorites
                .Where(x => x.UserId == userId).ToList();    
            if (favoriteExists != null)
            {
                _databaseContext.Favorites.RemoveRange(favoriteExists);
                _databaseContext.SaveChanges();
            }
        }

        public void Delete(int productId, string userId)
        {
            var existingFavorite = _databaseContext.Favorites
                .FirstOrDefault(x => x.UserId == userId && x.Product.Id == productId);
            
            if (existingFavorite != null)
            {
                _databaseContext.Favorites.Remove(existingFavorite);
                _databaseContext.SaveChanges();
            }           
        }        
    }
}
