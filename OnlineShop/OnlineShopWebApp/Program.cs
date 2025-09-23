using OnlineShopWebApp.Models;

namespace OnlineShopWebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddSingleton<IProductsStorage,InMemoryProductsStorage>();
            builder.Services.AddSingleton<ICartsStorage, InMemoryCartsStorage>();
            builder.Services.AddSingleton<IOrderStorage, InMemoryOrderStorage>();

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
