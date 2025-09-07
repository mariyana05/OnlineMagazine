using Microsoft.AspNetCore.Mvc;

namespace OnlineShopWebApp.Controllers
{
    public class CalculatorController : Controller
    {
        public IActionResult Index(double num1, double num2)
        {
            double result = num1 + num2;
            return Content ($"{num1} + {num2} = {result}");
        }
    }
}
