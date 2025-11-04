using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Db;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Areas.Admin.Models;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;
using Serilog;

namespace OnlineShopWebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);
            // добавляем DatabaseContext в качестве сервиса в приложении
            builder.Services.AddDbContext<DatabaseContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("Online_shop")));
            // добавляем IdentityContext в качестве сервиса в приложении
            builder.Services.AddDbContext<IdentityContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("Online_shop")));
            builder.Services.AddIdentity<User, IdentityRole>() //указываем тип пользователя
               .AddEntityFrameworkStores<IdentityContext>(); // устанавливаем тип хранения

            builder.Host.UseSerilog((context, services, configuration) =>
            {
                configuration
                    .ReadFrom.Configuration(context.Configuration)
                    .Enrich.WithProperty("ApplicationName", "OnlineShopWebApp");
            });

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddTransient<IProductsStorage, ProductsDbStorage>();
            builder.Services.AddTransient<ICartsStorage, CartsDbStorage>();
            builder.Services.AddTransient<IOrdersStorage, OrdersDbStorage>();
            builder.Services.AddSingleton<IUsersStorage, InMemoryUsersStorage>();
            builder.Services.AddTransient<IFavoriteStorage, FavoriteDbStorage>();
            builder.Services.AddSingleton<IRolesStorage, InMemoryRolesStorage>();

            var app = builder.Build();
            app.UseSerilogRequestLogging();

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication(); // подключение аутентификации
            app.UseAuthorization(); // подключение авторизации

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "MyArea",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            //app = builder.Build();

            // Применяем миграции
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
                db.Database.Migrate();
            }


            app.Run();
        }

    }
}
