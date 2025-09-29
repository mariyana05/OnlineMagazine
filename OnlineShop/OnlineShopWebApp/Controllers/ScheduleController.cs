using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;
using OnlineShopWebApp.ViewModel;

namespace OnlineShopWebApp.Controllers
{
    public class ScheduleController : Controller
    {
        private static List<Doctor> doctors = DoctorsStorage.GetAll();

        private static Shift morningShift = new Shift
        {
            Name = "Утро",
            StartTime = new TimeSpan(8, 0, 0),
            Duration = new TimeSpan(8, 0, 0)
        };

        private static List<Schedule> schedules = new List<Schedule>
    {
        new Schedule
        {
            Doctor = doctors[0],
            Day = DateTime.Today,
            Shift = morningShift,
            Appointments = new List<Appointment>
            {
                new Appointment { Time = DateTime.Today.AddHours(9), PatientName = "Пациент 1", Status = "Записан" },
                new Appointment { Time = DateTime.Today.AddHours(10).AddMinutes(30), PatientName = "Пациент 2", Status = "Записан" }
            }
        },
        new Schedule
        {
            Doctor = doctors[1],
            Day = DateTime.Today,
            Shift = morningShift,
            Appointments = new List<Appointment>()
        },
        new Schedule
        {
            Doctor = doctors[2],
            Day = DateTime.Today,
            Shift = morningShift,
            Appointments = new List<Appointment>()
        },
        new Schedule
        {
            Doctor = doctors[3],
            Day = DateTime.Today,
            Shift = morningShift,
            Appointments = new List<Appointment>()
        }
    };

        private ScheduleManager _scheduleManager = new ScheduleManager(schedules);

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

            ViewBag.DoctorName = doctors.FirstOrDefault(d => d.Id == doctorId)?.Name ?? "Врач";
            ViewBag.StartDate = start;

            return View(doctorSchedules);
        }
    }
}
    