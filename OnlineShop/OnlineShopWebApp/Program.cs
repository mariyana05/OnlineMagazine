using Microsoft.AspNetCore.Localization;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;
using System.Globalization;


namespace OnlineShopWebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
    //        
            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddSingleton<IProductsStorage, InMemoryProductsStorage>();
            builder.Services.AddSingleton<ICartsStorage, InMemoryCartsStorage>();
            builder.Services.AddSingleton<IOrdersStorage, InMemoryOrdersStorage>();
            builder.Services.AddSingleton<IUsersStorage, InMemoryUsersStorage>();
            builder.Services.AddSingleton<IFavoritesStorage, InMemoryFavoritesStorage>();
            builder.Services.AddSingleton<IRolesStorage, InMemoryRolesStorage>();

            var app = builder.Build();

            app.UseHttpsRedirection();
            app.UseRouting();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
