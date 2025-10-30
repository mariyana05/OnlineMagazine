using OnlineShop.Db.Models;
using System;
using System.Collections.Generic;

namespace OnlineShop.Db
{
    public class Favorite
    {
        public Guid Id { get; set; }
        public string UserId {  get; set; }
        public List<Product> Products{ get; set; }

        public Favorite()
        {
            Products = new List<Product>();
        }
        
    }
}
