namespace OnlineShopWebApp.Models
{
    public class Rating
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public DateTime CreateDate { get; set; }
        public List<Feedback> Feedbacks { get; set; }
        public double Grade { get; set; }
    }
}
