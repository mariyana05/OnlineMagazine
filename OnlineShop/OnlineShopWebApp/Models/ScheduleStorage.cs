namespace OnlineShopWebApp.Models
{
    public class ScheduleStorage
    {
        private static List<Doctor> doctors = DoctorsStorage.GetAll();

        private static Shift morningShift = new Shift
        {
            Name = "Утро",
            StartTime = new TimeSpan(8, 0, 0),
            Duration = new TimeSpan(8, 0, 0)
        };

        private static List<Schedule> schedules = new List<Schedule>
    {
        new Schedule
        {
            Doctor = doctors[0],
            Day = DateTime.Today,
            Shift = morningShift,
            Appointments = new List<Appointment>
            {
                new Appointment { Time = DateTime.Today.AddHours(9), PatientName = "Пациент 1", Status = "Записан" },
                new Appointment { Time = DateTime.Today.AddHours(10).AddMinutes(30), PatientName = "Пациент 2", Status = "Записан" }
            }
        },
        new Schedule
        {
            Doctor = doctors[1],
            Day = DateTime.Today,
            Shift = morningShift,
            Appointments = new List<Appointment>()
        },
        new Schedule
        {
            Doctor = doctors[2],
            Day = DateTime.Today,
            Shift = morningShift,
            Appointments = new List<Appointment>()
        },
        new Schedule
        {
            Doctor = doctors[3],
            Day = DateTime.Today,
            Shift = morningShift,
            Appointments = new List<Appointment>()
        }
    };

        private ScheduleManager _scheduleManager = new ScheduleManager(schedules);

    }
}
