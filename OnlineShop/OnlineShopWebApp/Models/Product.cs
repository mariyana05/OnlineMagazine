namespace OnlineShopWebApp.Models
{
        public record Product(string Name, string Cost, string Description)
        {
            private static int _productIdCounter = 1;
            public int Id { get; init; } = _productIdCounter++;
        }      

    
}
