using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class HomeController : Controller
    {
        private static List<Doctor> doctors = new List<Doctor>
        {
            new Doctor
            {
                Id = 1,
                Name = "Иван Иванов",
                Shift = ShiftType.FirstShift,
                Schedule = new List<ScheduleEntry>
                {
                    new ScheduleEntry { AppointmentTime = DateTime.Today.AddHours(9), Description = "Прием пациентов" },
                    new ScheduleEntry { AppointmentTime = DateTime.Today.AddHours(14), Description = "Консультация" }
                }
            },
            new Doctor
            {
                Id = 2,
                Name = "Мария Смирнова",
                Shift = ShiftType.FirstShift,
                Schedule = new List<ScheduleEntry>
                {
                    new ScheduleEntry { AppointmentTime = DateTime.Today.AddHours(10), Description = "Профосмотр" },
                    new ScheduleEntry { AppointmentTime = DateTime.Today.AddHours(15), Description = "Операция" }
                }
            },
            new Doctor
            {
                Id = 3,
                Name = "Алексей Петров",
                Shift = ShiftType.SecondShift,
                Schedule = new List<ScheduleEntry>
                {
                    new ScheduleEntry { AppointmentTime = DateTime.Today.AddHours(16), Description = "Прием пациентов" },
                    new ScheduleEntry { AppointmentTime = DateTime.Today.AddHours(20), Description = "Консультация" }
                }
            },
            new Doctor
            {
                Id = 4,
                Name = "Елена Васильева",
                Shift = ShiftType.SecondShift,
                Schedule = new List<ScheduleEntry>
                {
                    new ScheduleEntry { AppointmentTime = DateTime.Today.AddHours(17), Description = "Профосмотр" },
                    new ScheduleEntry { AppointmentTime = DateTime.Today.AddHours(21), Description = "Обход" }
                }
            }
        };

        public ActionResult Index()
        {
            // Передаем весь список врачей в представление
            return View(doctors);
        }
    }
}
public IActionResult Index()
        {
            return View();
        }
    }
}
