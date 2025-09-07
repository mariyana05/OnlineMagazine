using Microsoft.AspNetCore.Mvc;

namespace OnlineShopWebApp.Controllers
{
    public class CalcController : Controller
    {
        public IActionResult Index(string a = "0", string b = "0", string c = "+")
        {
            string[] validOperations = new string[] { "+", "-", "*", "/"};
            if (!validOperations.Contains(c))
            {
                return Content("Неправильный знак арифметической операции. Используйте +, -, *, /");
            }
            bool isValidNumOne = double.TryParse(a, out double numberOne);
            bool isValidNumTwo = double.TryParse(b, out double numberTwo);
            if (!isValidNumOne) numberOne = 0;
            if (!isValidNumTwo) numberTwo = 0;
            if (string.IsNullOrEmpty(c)) 
                c = "+";

            double result = 0;
            string operationSymbol = c;

            switch (c)
            {
                    case "+":
                    result = numberOne + numberTwo;
                    break;
                    case "-":
                    result = numberOne - numberTwo;
                    break;
                    case "*":
                    result = numberOne * numberTwo;
                    break;
                    case "/":
                    if (numberTwo == 0)
                    {
                        return Content($"На ноль делеть нельзя");
                    }
                    result = numberOne / numberTwo;
                    break;
            }
            string answer = $"{numberOne} {operationSymbol} {numberTwo} = {result}";
            return Content(answer);

        }
    }
}
