namespace OnlineShopWebApp.Models
{
    public class Product
    {
        private static int idCount = 0;
        public int Id { get; set; }
        public string Name { get; set; }
        public string Cost { get; set; }
        public string Description { get; set; }
        public Product(string name, string cost, string description)
        {
            Id = idCount;
            Name = name;
            Cost = cost;
            Description = description;

            idCount += 1; 

        }
        
        public override string ToString()
        {
            return $"{Id}\n{Name}\n{Cost}";
        }

    }
}
