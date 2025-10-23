using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;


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

//        public ActionResult Index(DateTime? date)
//        {
//            DateTime selectedDate = date ?? DateTime.Today;

            var schedulesOnDate = _scheduleStorage.GetSchedulesByDate(selectedDate);

//            return View(schedulesOnDate);
//        }
//        public ActionResult NextDay(DateTime currentDate)
//        {
//            return RedirectToAction("Index", new { date = currentDate.AddDays(1) });
//        }

//        public ActionResult PreviousDay(DateTime currentDate)
//        {
//            return RedirectToAction("Index", new { date = currentDate.AddDays(-1) });
//        }

//        public ActionResult DoctorSchedule(int doctorId, DateTime? startDate)
//        {
//            DateTime start = startDate ?? DateTime.Today;

            var doctorSchedules = _scheduleStorage.GetSchedulesByDoctorForWeek(doctorId, start);

//            ViewBag.DoctorName = _doctorStorage.GetById(doctorId)?.Name ?? "Врач";
//            ViewBag.StartDate = start;

//            return View(doctorSchedules);
//        }
//    }
    
//}

