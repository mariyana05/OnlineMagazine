using OnlineShopWebApp.Interface;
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
            builder.Services.AddSingleton<IDoctorsStorage, InMemoryDoctorsStorage>();           
            builder.Services.AddSingleton<IScheduleStorage, InMemoryScheduleStorage>();
            builder.Services.AddSingleton<IShiftStorage, InMemoryShiftStorage>();
            builder.Services.AddSingleton<IAppointmentsStorage, InMemoryAppointmentsStorage>();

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
