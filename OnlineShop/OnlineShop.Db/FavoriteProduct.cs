using OnlineShop.Db.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Db
{
    public class FavoriteProduct
    {
        public Guid FavoriteId { get; set; }
        public Favorite Favorite { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}
