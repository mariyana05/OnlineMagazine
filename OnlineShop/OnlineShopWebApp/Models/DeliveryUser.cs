namespace OnlineShopWebApp.Models
{
    public class DeliveryUser
    {
        public Guid Id { get; set; } 
        public string Name { get; set; }
        public string Address {  get; set; }
        public string Phone { get; set; }
        public DateTime DatePurchase {  get; set; }
        public string Commit { get; set; }

    }
}
