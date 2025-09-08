namespace OnlineShopWebApp.Models
{
        public record Product(string Name, string Cost, string Description)
        {
            private static int productIdCounter = 1;
            public int Id { get; init; } = productIdCounter++;
        }      

    
}
