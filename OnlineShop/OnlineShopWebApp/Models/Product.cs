namespace OnlineShopWebApp.Models
{
    public record Product(int Id, string Name, decimal Cost, string? Description)
    {
        public string? PhotoPath { get; init; } = "/img/imgDoctor.jpg";
        
    }

}
