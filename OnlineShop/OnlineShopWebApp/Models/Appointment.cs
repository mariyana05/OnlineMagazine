namespace OnlineShopWebApp.Models
{
    // запись
    public class Appointment
    {
        public DateTime Time { get; set; }
        public TimeSpan Duration { get; set; } // длительность приема
        public string PatientName { get; set; }
        
        // Не подтвержден, подтвержден, перенесен, отменен
        public string Status { get; set; }
    }
}
