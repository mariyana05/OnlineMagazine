using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class ProductController : Controller
    {
       private static List <Product> products = new List<Product> 
       {
                new Product ("Name1", "Cost1", "Ddescription1"),
                new Product ("Name2", "Cost2", "Ddescription2"),
                new Product ("Name3", "Cost3", "Ddescription3")
       };
        public string Index(int id)
        {
            var product = products.FirstOrDefault (x => x.Id == id);
            return $"{product.Id}\n{product.Name}\n{product.Cost}\n{product.Description}";
        }
    }
}
