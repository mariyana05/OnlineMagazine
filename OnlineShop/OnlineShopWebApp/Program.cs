using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Db;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Areas.Admin.Models;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;
using Review.Domain;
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
           
            builder.Services.AddDbContext<DataBaseContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("reviews")));
            
            builder.Services.AddIdentity<User, IdentityRole>()
               .AddEntityFrameworkStores<DatabaseContext>();

            // настройки кук
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.LoginPath = "/Account/Index";
                options.LogoutPath = "/Account/Logout";
                options.Cookie = new CookieBuilder
                {
                    IsEssential = true,
                };
            });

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
            builder.Services.AddTransient<IFavoriteStorage, FavoriteDbStorage>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<IBasketService, BasketService>();

            var app = builder.Build();

            app.UseSerilogRequestLogging();
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "MyArea",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            // ✅ ИСПРАВЛЕНИЕ: Migrate ТОЛЬКО в Development!
            //using (var scope = app.Services.CreateScope())
            //{
            //    var env = app.Services.GetRequiredService<IWebHostEnvironment>();
            //    if (env.IsDevelopment())  // ✅ Только dev!
            //    {
            //        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            //        db.Database.Migrate();
            //    }
            //}

            // Добавляем инициализацию Identity
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var userManager = services.GetRequiredService<UserManager<User>>();
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                IdentityInitializer.Initialize(userManager, roleManager);
            }

            app.Run();
        }
    }
}


