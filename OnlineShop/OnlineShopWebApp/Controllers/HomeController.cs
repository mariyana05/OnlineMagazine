using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Interface;


namespace OnlineShopWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IScheduleStorage _scheduleStorage;
        private readonly IDoctorsStorage _doctorStorage;

        public HomeController(IScheduleStorage scheduleStorage, IDoctorsStorage doctorStorage)
        {
            _scheduleStorage = scheduleStorage;
            _doctorStorage = doctorStorage;
        }
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult NextDay(DateTime currentDate)
        {
            return RedirectToAction("Index", new { date = currentDate.AddDays(1) });
        }

        public ActionResult PreviousDay(DateTime currentDate)
        {
            return RedirectToAction("Index", new { date = currentDate.AddDays(-1) });
        }
        
    }

}

