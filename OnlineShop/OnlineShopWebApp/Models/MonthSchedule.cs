namespace OnlineShopWebApp.Models
{
    public class MonthSchedule
    {
        public List<Doctor> Doctors { get; set; }
        public List<DateTime> Dates { get; set; }
        public List<DaySchedule> DaySchedules { get; set; }
    }
}
