using OnlineShopWebApp.Interface;

namespace OnlineShopWebApp.Models
{
    public class InMemoryScheduleStorage : IScheduleStorage
    {
        private readonly IDoctorsStorage _doctorsStorage;
        private List<Doctor> doctors;
        private List<Schedule> schedules;

        public InMemoryScheduleStorage(IDoctorsStorage doctorsStorage)
        {
            _doctorsStorage = doctorsStorage;
            doctors = _doctorsStorage.GetAll();

            var doctor1 = new Doctor
            {
                Name = "Иванов Иван Иванович",
                Shift = Shift.MorningShift,
                Appointments = new List<Appointment>
                {
                    new Appointment
                    {
                        Time = DateTime.Today.AddHours(9),
                        Duration = TimeSpan.FromHours(1),
                        PatientName = "Пациент 1",
                        Status = "Записан"
                    },
                    new Appointment { Time = DateTime.Today.AddHours(10).AddMinutes(30), PatientName = "Пациент 2", Status = "Записан" }
                }
            };

            var doctor2 = new Doctor
            {
                
                Name = "Петров Петр Петрович",
                Shift = Shift.EveningShift,
                Appointments = new List<Appointment>
                {
                    new Appointment { Time = DateTime.Today.AddHours(9), PatientName = "Пациент 1", Status = "Записан" },
                    new Appointment { Time = DateTime.Today.AddHours(10).AddMinutes(30), PatientName = "Пациент 2", Status = "Записан" }
                }
            };
           
            schedules = new List<Schedule>()
            {
                new Schedule {Day = new DateTime(2025, 10, 20), Doctors = [doctor1, doctor2] },
                new Schedule {Day = new DateTime(2025, 10, 21), Doctors = [doctor1, doctor2] },
                new Schedule {Day = new DateTime(2025, 10, 22), Doctors = [doctor1, doctor2] },
                new Schedule {Day = new DateTime(2025, 10, 23), Doctors = [doctor1, doctor2] },
                new Schedule {Day = new DateTime(2025, 10, 24), Doctors = [doctor1, doctor2] },
                new Schedule {Day = new DateTime(2025, 10, 25), Doctors = [doctor1, doctor2] },
            };
        }
        public List<Schedule> GetAll()
        {
            return schedules;
        }
        // Получить расписание всех врачей на выбранную дату
        public Schedule GetSchedulesByDate(DateTime date)
        {

            return GetAll().SingleOrDefault(s => s.Day.Date == date.Date);
        }

        // Получить расписание конкретного врача на выбранную неделю
        public List<Schedule> GetSchedulesByDoctorForWeek(int doctorId, DateTime startDate)
        {
            return [];
            //DateTime endDate = startDate.AddDays(7);
            //return _scheduleStorage.GetAll().SingleOrDefault(s => s.Day.Date >= startDate.Date && s.Day.Date < endDate.Date)

            //    && s.Day.Date < endDate.Date
            //    s.Doctors.Id == doctorId
            //    && s.Day.Date >= startDate.Date
            //    && s.Day.Date < endDate.Date).ToList();
        }

    }
}
