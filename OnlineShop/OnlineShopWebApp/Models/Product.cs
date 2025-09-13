namespace OnlineShopWebApp.Models
{
        public record Product(string Name, decimal Cost, string Description)
        {           
           private static int _productIdCounter = 1;
           public string? PhotoPath { get; } = "/img/anyProduct.png5bb7b936546a7841b184d255c5a07fdc.jpg";
           public int Id { get; init; } = _productIdCounter++;
        }      

    
}
