using Microsoft.AspNetCore.Mvc;

namespace OnlineShopWebApp.Controllers
{
    public class CalculatorController : Controller
    {
        public IActionResult Index(string num1 = "0", string num2 = "0", string signOperation = "+")
        {
            var validOperations = new string[] { "+", "-", "*"};
            if (!validOperations.Contains(signOperation))
            {
                return Content("Неправильный знак арифметической операции. Используйте +, -, *");
            }
           var isValidNumOne = double.TryParse(num1, out double numberOne);
           var isValidNumTwo = double.TryParse(num2, out double numberTwo);
            if (!isValidNumOne)
            {
                numberOne = 0;
            }
           
            if (!isValidNumTwo)             
            {
                numberTwo = 0;
            }
            if (string.IsNullOrEmpty(signOperation)) 
            signOperation = "+";

            double result = 0;            

            switch (signOperation)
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
            }
            var answer = $"{numberOne} {signOperation} {numberTwo} = {result}";
            return Content(answer);

        }
    }
}
