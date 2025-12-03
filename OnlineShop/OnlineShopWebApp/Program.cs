using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Handlers;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;
using OnlineShopWebApp.Services;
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
            //builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<IBasketService, BasketService>();

            // Добавляем сервисы для Review API и сессий
            builder.Services.AddTransient<AuthDelegatingHandler>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddSession(); // Для хранения токена
            builder.Services.AddHttpClient<IReviewService, ReviewService>("ReviewApi", client =>
            {
                client.BaseAddress = new Uri("https://localhost:7274/");
            }).AddHttpMessageHandler<AuthDelegatingHandler>();

            builder.Services.AddHttpClient<AuthService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7274/"); // Ваш API
            });
           
            var app = builder.Build();

            app.UseSerilogRequestLogging();
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseCors("AllowAny");
            app.UseSession();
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
             
            using (var scope = app.Services.CreateScope())
            {
                var env = app.Services.GetRequiredService<IWebHostEnvironment>();
                if (env.IsDevelopment())  
                {
                    var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
                    db.Database.Migrate();
                }
            }            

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


