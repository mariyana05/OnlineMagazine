using System;
using System.Collections.Generic;

namespace OnlineShop.Db.Models
{
    public class Favorite
    {
        public Guid Id { get; set; }
        public string UserId {  get; set; }
        public List<FavoriteProduct> FavoriteProducts { get; set; } = new List<FavoriteProduct>();
              
    }
}
