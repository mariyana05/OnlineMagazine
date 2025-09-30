using OnlineShopWebApp.Interface;

namespace OnlineShopWebApp.Models
{
    public class InMemoryScheduleStorage : IScheduleStorage
    {
        private readonly IDoctorsStorage _doctorsStorage;
        private List<Doctor> doctors;
        private List<Schedule> schedules;

        private static Shift firstShift = new Shift
        {
            Name = "Утро",
            StartTime = new TimeSpan(8, 0, 0),
            Duration = new TimeSpan(8, 0, 0)
        };
        private static Shift twoShift = new Shift
        {
            Name = "Утро",
            StartTime = new TimeSpan(14, 0, 0),
            Duration = new TimeSpan(8, 0, 0)
        };
        public InMemoryScheduleStorage(IDoctorsStorage doctorsStorage)
        {
            _doctorsStorage = doctorsStorage;
            doctors = _doctorsStorage.GetAll();

            schedules = new List<Schedule>
            {

        new Schedule
        {
            Doctor = doctors[0],
            Day = DateTime.Today,
            Shift = firstShift,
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
            Shift = firstShift,
            Appointments = new List<Appointment>()
        },
        new Schedule
        {
            Doctor = doctors[2],
            Day = DateTime.Today,
            Shift = twoShift,
            Appointments = new List<Appointment>()
        },
        new Schedule
        {
            Doctor = doctors[3],
            Day = DateTime.Today,
            Shift = twoShift,
            Appointments = new List<Appointment>()
        }
            };
        }
        
        public List<Schedule> GetAll()
        {
            return schedules;
        }

    }
}
