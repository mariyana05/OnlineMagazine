using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class ScheduleController : Controller
    {
        public IActionResult Schedule()
        {
            var nextMonth = DateTime.Today.AddMonths(1);
            int daysInMonth = DateTime.DaysInMonth(nextMonth.Year, nextMonth.Month);
            var doctors = new List<DoctorShiftViewModel>
    {
        new DoctorShiftViewModel { DoctorId = 1, DoctorName = "Врач 1" },
        new DoctorShiftViewModel { DoctorId = 2, DoctorName = "Врач 2" },
        new DoctorShiftViewModel { DoctorId = 3, DoctorName = "Врач 3" },
        new DoctorShiftViewModel { DoctorId = 4, DoctorName = "Врач 4" }
    };

            var days = new List<DayScheduleViewModel>();

            for (int day = 1; day <= daysInMonth; day++)
            {
                var date = new DateTime(nextMonth.Year, nextMonth.Month, day);
                days.Add(new DayScheduleViewModel
                {
                    Date = date,
                    DayOfWeek = date.ToString("dddd"),
                    DoctorShifts = doctors.Select(d => new DoctorShiftViewModel
                    {
                        DoctorId = d.DoctorId,
                        DoctorName = d.DoctorName,
                        SelectedShift = null // по умолчанию
                    }).ToList()
                });
            }

            return View(days);
        }
        public IActionResult MonthlySchedule()
        {
            var nextMonth = DateTime.Today.AddMonths(1);
            int daysInMonth = DateTime.DaysInMonth(nextMonth.Year, nextMonth.Month);

            var doctors = new List<(int Id, string Name)>
    {
        (1, "Врач 1"),
        (2, "Врач 2"),
        (3, "Врач 3"),
        (4, "Врач 4")
    };

            var shifts = new List<string> { "Первая смена", "Вторая смена", "Больничный", "Отгул" };

            var schedule = new List<DoctorScheduleDay>();
            var rnd = new Random();

            for (int day = 1; day <= daysInMonth; day++)
            {
                var date = new DateTime(nextMonth.Year, nextMonth.Month, day);
                var daySchedule = new DoctorScheduleDay { Date = date };

                foreach (var doc in doctors)
                {
                    var shift = shifts[rnd.Next(shifts.Count)];
                    daySchedule.DoctorShifts.Add(new DoctorShift
                    {
                        DoctorId = doc.Id,
                        DoctorName = doc.Name,
                        Shift = shift
                    });
                }
                schedule.Add(daySchedule);
            }
            return View(schedule);
        }
    }
}
