using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class StartController : Controller
    {
        public IActionResult Hello()
        {
            var dateTimeNow = DateTime.Now.Hour;
            if (dateTimeNow < 6)
            {
                return Content("Доброй ночи");
            }
            if (dateTimeNow < 11)
            {
                return Content("Доброе утро");
            }
            if (dateTimeNow < 17)
            {
                return Content("Добрый день");
            }
            return Content("Добрый вечер");


        }
    }
}
