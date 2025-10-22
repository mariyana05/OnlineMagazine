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
                Doctors = doctors,
                ShiftSelectLists = shiftList
            };
            return View(nameof(CreateSchedule), createSchedule);
        }
        [HttpPost]
        public IActionResult Create(CreateSchedule createSсhedule)
        {
           return View();
        }
    }
}
