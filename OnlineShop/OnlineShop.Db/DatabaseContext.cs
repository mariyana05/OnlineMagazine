using Microsoft.EntityFrameworkCore;

namespace OnlineShop.Db.Models
{
    public class DatabaseContext : DbContext
    {
        // Доступ к таблицам
        public DbSet<Product> Products { get; set; }

        public DatabaseContext(DbContextOptions <DatabaseContext> options)
            : base(options)
        {
            Database.EnsureCreated(); //создаем БД при первом обращении
        }       

    }
}
