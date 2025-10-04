namespace OnlineShopWebApp.Models
{
    public class DoctorScheduleDay
    {
        public DateTime Date { get; set; }
        public string DayOfWeek => Date.ToString("dddd");
        public List<DoctorShift> DoctorShifts { get; set; } = new List<DoctorShift>();
    }

    public class DoctorShift
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string Shift { get; set; } // Например, "Первая смена", "Вторая смена", "Больничный", "Отгул"
    }

}
