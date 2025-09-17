using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class DoctorController : Controller
    {
        public IActionResult Index(int id)
        {
            var doctor = DoctorsStorage.GetById(id);
            
            return View(doctor);
        }
    }
}
