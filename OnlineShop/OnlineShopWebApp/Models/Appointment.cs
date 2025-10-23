namespace OnlineShopWebApp.Models
{
    // запись
    public class Appointment
    {
        public Guid Id { get; set; }
        public Doctor Doctor { get; set; }
        public DateTime Day { get; set; }
        public DateTime StartTime { get; set; }
        public TimeSpan Duration { get; set; } // длительность приема
        public string PatientName { get; set; }
        
        // Не подтвержден, подтвержден, перенесен, отменен
        public string Status { get; set; }
    }
}
