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
        public List<CartItem> CartItems {get; set;}
        public List<Favorite> Favorites { get; set; }

        public Product() 
        { 
            CartItems = new List<CartItem>();

            Favorites = new List<Favorite>();
        }
    }
}
