using System.Data;

namespace OnlineShopWebApp.Models
{
    public class ScheduleEntery
    {         
        public DateTime AppointmentStart { get; set; }
        public TimeSpan Duration { get; set; }
        public string Description { get; set; }
        public DateTime AppointmentEnd => AppointmentStart.Add(Duration);

        public Pacient Pacient { get; set; }

    }
}