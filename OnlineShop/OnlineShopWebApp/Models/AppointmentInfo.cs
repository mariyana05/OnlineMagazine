namespace OnlineShopWebApp.Models
{
    public class AppointmentInfo
    {
        public TimeSpan Time { get; set; }
        public Appointment Appointment { get; set; } // null если свободно
    }
}
