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

            // добавл€ем DatabaseContext в качестве сервиса в приложении
            builder.Services.AddDbContext<DatabaseContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("Online_shop")));
            // добавл€ем IdentityContext в качестве сервиса в приложении
            //builder.Services.AddDbContext<IdentityContext>(options =>
            //options.UseSqlServer(builder.Configuration.GetConnectionString("Online_shop")));
            builder.Services.AddIdentity<User, IdentityRole>() //указываем тип пользовател€
               .AddEntityFrameworkStores<DatabaseContext>(); // устанавливаем тип хранени€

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
            builder.Services.AddSingleton<IUsersStorage, InMemoryUsersStorage>();
            builder.Services.AddTransient<IFavoriteStorage, FavoriteDbStorage>();
            builder.Services.AddSingleton<IRolesStorage, InMemoryRolesStorage>();

            var app = builder.Build();
            //using (var scope = app.Services.CreateScope())
            //{
            //    var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            //    db.Database.EnsureDeleted();
            //}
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
            

            // ѕримен€ем миграции
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
                db.Database.Migrate();
            }
            // ѕримен€ем миграции дл€ IdentityContext
            //using (var scope = app.Services.CreateScope())
            //{
            //    var identityDb = scope.ServiceProvider.GetRequiredService<IdentityContext>();
            //    identityDb.Database.Migrate();
            //}
            // ƒобавл€ем инициализацию Identity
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
