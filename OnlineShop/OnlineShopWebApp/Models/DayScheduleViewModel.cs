namespace OnlineShopWebApp.Models
{
    public class DayScheduleViewModel
    {
        public DateTime Date { get; set; }
        public string DayOfWeek { get; set; }
        public List<string> Shifts { get; set; } = new List<string> { "Первая смена", "Вторая смена", "Больничный", "Отгул" };
        public List<DoctorShiftViewModel> DoctorShifts { get; set; }
    }
}
