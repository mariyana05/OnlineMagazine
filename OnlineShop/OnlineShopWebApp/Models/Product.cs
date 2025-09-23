namespace OnlineShopWebApp.Models
{
    public record Product(int Id, string Name, decimal Cost, string? Description)
    {
        public string? PhotoPath { get; init; } = "/img/imgDoctor.jpg";
        public override string ToString() => $"{Id}{Environment.NewLine}{Name}{Environment.NewLine}{Cost:c}";
    }

}
