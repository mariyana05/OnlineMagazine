using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class StartController : Controller
    {
        public IActionResult Hello()
        {
            var currentTime = DateTime.Now.Hour;
            if (currentTime < 6)
            {
                return Content("Доброй ночи");
            }
            if (currentTime < 11)
            {
                return Content("Доброе утро");
            }
            if (currentTime < 17)
            {
                return Content("Добрый день");
            }
            return Content("Добрый вечер");


        }
    }
}
