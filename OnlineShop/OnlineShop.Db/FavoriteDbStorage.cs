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
        public Favorite? GetById(string userId)
        {
            return _databaseContext.Favorites
                .Include(x => x.FavoriteProducts)
                .FirstOrDefault(x => x.UserId == userId);
        }
        public void Add(Product product, string userId)
        {
            var favoriteExists = GetById(userId);
            if (favoriteExists == null)
            {
                _databaseContext.Favorites.Add(new Favorite()
                {
                    UserId = userId,
                    FavoriteProducts = new List<FavoriteProduct>()
                    {
                       new FavoriteProduct{ Product = product }                       
                    }
                });
            }
            else
            {
                var existingProduct = favoriteExists.FavoriteProducts.FirstOrDefault(favoriteproduct => favoriteproduct.Product.Id == product.Id);
                if (existingProduct == null)
                {
                    favoriteExists.FavoriteProducts.Add(new FavoriteProduct
                    { 
                        Product = product 
                    });
                }
            }
            _databaseContext.SaveChanges();
        }
        public void Clear(string userId)
        {
            var favoriteExists = GetById(userId);
            if (favoriteExists != null)
            {
                _databaseContext.Favorites.RemoveRange(favoriteExists);
                _databaseContext.SaveChanges();
            }
        }
        public void Delete(int productId, string userId)
        {
            var existingFavorite = GetById(userId);
            var productExists = existingFavorite.Products
                 .FirstOrDefault(p => p.Id == productId);
            if (productExists != null)
            {
                existingFavorite.Products.Remove(productExists);
                _databaseContext.SaveChanges();
            }
        }

        public void Update(Favorite favorite)
        {
            _databaseContext.Favorites.Update(favorite);
            _databaseContext.SaveChanges();
        }
    }
}
