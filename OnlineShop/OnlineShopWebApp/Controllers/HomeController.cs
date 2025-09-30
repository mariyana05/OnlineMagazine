using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;
using OnlineShopWebApp.ViewModel;

namespace OnlineShopWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IScheduleManager _scheduleManager;
        private readonly IDoctorsStorage _doctorStorage;

        public HomeController(IScheduleManager scheduleManager, IDoctorsStorage doctorStorage)
        {
            _scheduleManager = scheduleManager;
            _doctorStorage = doctorStorage;
        }        

        public ActionResult Index(DateTime? date)
        {
            DateTime selectedDate = date ?? DateTime.Today;

            var schedulesOnDate = _scheduleManager.GetSchedulesByDate(selectedDate);

            var model = new ScheduleViewModel
            {
                Date = selectedDate,
                Schedules = schedulesOnDate
            };

            return View(model);
        }
        public ActionResult NextDay(DateTime currentDate)
        {
            return RedirectToAction("Index", new { date = currentDate.AddDays(1) });
        }

        public ActionResult PreviousDay(DateTime currentDate)
        {
            return RedirectToAction("Index", new { date = currentDate.AddDays(-1) });
        }

        public ActionResult DoctorSchedule(int doctorId, DateTime? startDate)
        {
            DateTime start = startDate ?? DateTime.Today;

            var doctorSchedules = _scheduleManager.GetSchedulesByDoctorForWeek(doctorId, start);

            ViewBag.DoctorName = _doctorStorage.GetById(doctorId)?.Name ?? "Врач";
            ViewBag.StartDate = start;

            return View(doctorSchedules);
        }
    }
    
}

