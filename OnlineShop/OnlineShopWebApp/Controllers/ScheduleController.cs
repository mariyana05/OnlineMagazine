using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Interface;
using System.Data;

namespace OnlineShopWebApp.Controllers
{
    public class ScheduleController : Controller
    {
        private readonly IDoctorsStorage _doctorsStorage;
        private readonly IScheduleStorage _scheduleStorage;
        public ScheduleController (IDoctorsStorage doctorsStorage, IScheduleStorage scheduleStorage) 
        {
            _doctorsStorage = doctorsStorage;
            _scheduleStorage = scheduleStorage;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult AddSchedule()
        {
            
            return View();
        }
    }
}
