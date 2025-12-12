using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Handlers;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Services;
using Serilog;

namespace OnlineShopWebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers().AddNewtonsoftJson(options =>
    {
        // Настройки Newtonsoft.Json
        options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
        options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
    });

            // добавляем DatabaseContext в качестве сервиса в приложении
            builder.Services.AddDbContext<DatabaseContext>(options =>
               options.UseSqlServer(builder.Configuration.GetConnectionString("Online_shop")));
                      
            builder.Services.AddIdentity<User, IdentityRole>().AddEntityFrameworkStores<DatabaseContext>();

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
            builder.Services.AddScoped<IBasketService, BasketService>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddTransient<AuthDelegatingHandler>();
            // 0. НЕАВТОРИЗОВАННЫЙ клиент — для публичных API (отзывы, товары)
            builder.Services.AddHttpClient("UnauthenticatedClient", client =>
            {
                client.BaseAddress = new Uri("https://localhost:7274/");
                client.Timeout = TimeSpan.FromSeconds(160);
            })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler()); // Только базовый handler
            // 1. TokenService — БЕЗ handler
            builder.Services.AddHttpClient<ITokenService, TokenService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7274/");
            });

            // 2. ApiService — С handler (автоматическая регистрация Transient)
            builder.Services.AddHttpClient<IApiService, ApiService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7274/");
                client.Timeout = TimeSpan.FromSeconds(90);
            })
            .AddHttpMessageHandler<AuthDelegatingHandler>(); // ← Всё!
                                                             
            //// 3. Регистрация самого handler'а (transient по умолчанию норм)
            //builder.Services.AddTransient<AuthDelegatingHandler>();

            builder.Services.AddTransient<IReviewService, ReviewService>();

            var app = builder.Build();

            app.UseSerilogRequestLogging();
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseCors("AllowAny");            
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


