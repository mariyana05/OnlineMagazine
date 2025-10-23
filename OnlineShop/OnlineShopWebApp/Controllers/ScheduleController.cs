using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;
using System.Data;

namespace OnlineShopWebApp.Controllers
{
    public class ScheduleController : Controller
    {
        private readonly IDoctorsStorage _doctorsStorage;
        private readonly IScheduleStorage _scheduleStorage;
        private readonly IShiftStorage _shiftStorage;
        public ScheduleController (IDoctorsStorage doctorsStorage, IScheduleStorage scheduleStorage, IShiftStorage shiftStorage) 
        {
            _doctorsStorage = doctorsStorage;
            _scheduleStorage = scheduleStorage;
            _shiftStorage = shiftStorage;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Create()
        {
            var doctors = _doctorsStorage.GetAll();
            var shiftList = _shiftStorage.GetShiftDropDownItems();
            var createSchedule = new CreateSchedule
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(30),
                Doctors = doctors,
                ShiftSelectLists = shiftList
            };
            return View(nameof(Create), createSchedule);
        }
        [HttpPost]
        public IActionResult MonthSchedule(CreateSchedule firstDaySchedule)
        {
            if (!ModelState.IsValid)
            {
                var shiftList = _shiftStorage.GetShiftDropDownItems();
                firstDaySchedule.ShiftSelectLists = shiftList;
                return View(nameof(Create), firstDaySchedule);
            }
            var scheduleList = _scheduleStorage.GetSchedulesByMonth(firstDaySchedule);
            var doctors = _doctorsStorage.GetAll();
            var dates = scheduleList.Select(s => s.Day).ToList();
            var monthSchedule = new MonthSchedule
            {
                Doctors = doctors,
                Dates = dates,
                MonthSchedules = scheduleList
            };

            return View(nameof(MonthSchedule), monthSchedule);
        }       

    }
}
    
