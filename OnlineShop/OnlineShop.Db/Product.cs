using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace OnlineShop.Db.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [Precision(18, 2)]
        public decimal Cost { get; set; }
        public string Description { get; set; }
        public string PhotoPath { get; set; } = "/img/imgDoctor.jpg";
        public List<CartItem> CartItems {get; set;} = new List<CartItem>();
        public List<FavoriteProduct> Favorites { get; set; } = new List<FavoriteProduct>();
       
    }
}
