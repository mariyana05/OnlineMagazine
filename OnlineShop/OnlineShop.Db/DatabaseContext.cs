using Microsoft.EntityFrameworkCore;

namespace OnlineShop.Db.Models
{
    public class DatabaseContext : DbContext
    {
        // Доступ к таблицам
        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Order> Orders { get; set; }

        public DatabaseContext(DbContextOptions <DatabaseContext> options)
            : base(options)
        {
            Database.EnsureCreated(); //создаем БД при первом обращении
        }       

    }
}
