using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class StartController : Controller
    {
        public IActionResult Hello()
        {
            int dateTime = DateTime.Now.Hour;
            if (dateTime >= 0 && dateTime < 6)
            {
                return Content ("Доброй ночи");
            }
            if (dateTime >= 6 && dateTime < 11)
            {
                return Content ("Доброе утро");
            }
            if (dateTime >= 12 && dateTime < 17)
            {
                return Content ("Добрый день");
            }            
                return Content ("Добрый вечер");
            

        }
    }
}
