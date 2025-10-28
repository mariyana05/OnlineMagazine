using OnlineShop.Db.Models;
using System;

namespace OnlineShop.Db
{
    public class Favorite
    {
        public Guid Id { get; set; }
        public string UserId {  get; set; }
        public Product Product { get; set; }
    }
}
