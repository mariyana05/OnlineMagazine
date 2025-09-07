namespace OnlineShopWebApp.Models
{
    public class Product
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Cost { get; set; }
        public string Description { get; set; }
        public Product(string id, string name, string cost)
        {
            Id = id;
            Name = name;
            Cost = cost;
        }
        public override string ToString()
        {
            return $"{Id}\n{Name}\n{Cost}";
        }

    }
}
