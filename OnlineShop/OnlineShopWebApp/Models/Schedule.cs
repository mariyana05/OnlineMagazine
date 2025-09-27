namespace OnlineShopWebApp.Models
{
    public class Schedule
    {
        public Doctor Doctor { get; set; }
        public DateTime Day { get; set; }
        public Shift Shift { get; set; }
        public List<Appointment> Appointments { get; set; } = new List<Appointment>();

        public List<AppointmentInfo> GetScheduleWithAppointments(TimeSpan appointmentDuration)
        {
            return Shift.GetScheduleWithAppointments(Appointments, appointmentDuration);
        }
    }
}

