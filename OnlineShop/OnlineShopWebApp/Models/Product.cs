namespace OnlineShopWebApp.Models
{
        public record Product(string Name, decimal Cost, string Description)
        {           
           private static int _productIdCounter = 1;
           public string? PhotoPath { get; } = "/img/imgDoctor.jpg";
           public int Id { get; init; } = _productIdCounter++;
        }      

    
}
