using OnlineShop.Db.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Db
{
    [Table("FavoriteItems")]
    public class FavoriteItem
    {
        public Guid Id { get; set; }
        public Guid FavoriteId { get; set; }
        public Favorite Favorite { get; set; }
        public Product Product { get; set; }
    }
}
