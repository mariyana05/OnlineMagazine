namespace OnlineShopWebApp.Models
{
    public class MonthSchedule
    {
        public DateTime FirstDay { get; set; }
        public DaySchedule DaySchedule { get; set; }
        public int LengthDays { get; set; }
    }
}
