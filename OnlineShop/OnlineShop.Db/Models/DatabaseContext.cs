using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace OnlineShop.Db.Models
{
    public class DatabaseContext : IdentityDbContext<User>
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
            //Database.Migrate(); 
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Product1", Cost = 100, Description = "Description1", PhotoPath = "/img/imgDoctor.jpg" },
                new Product { Id = 2, Name = "Product2", Cost = 200, Description = "Description2", PhotoPath = "/img/imgDoctor.jpg" },
                new Product { Id = 3, Name = "Product3", Cost = 300, Description = "Description3", PhotoPath = "/img/imgDoctor.jpg" }
            );
        }
    }
}
