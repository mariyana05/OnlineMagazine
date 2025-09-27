namespace OnlineShopWebApp.Models
{
    public class Appointment
    {
        public DateTime Time { get; set; }
        public TimeSpan Duration { get; set; } // длительность приема
        public string PatientName { get; set; }
        public string Status { get; set; }
    }
}
