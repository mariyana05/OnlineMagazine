using OnlineShopWebApp.Interface;

namespace OnlineShopWebApp.Models
{
    public class InMemoryAppointmentsStorage : IAppointmentsStorage
    {
        private readonly IDoctorsStorage _doctorsStorage;
        public InMemoryAppointmentsStorage(IDoctorsStorage doctorsStorage)
        {
            _doctorsStorage = doctorsStorage;
        }
        public List<Appointment> GetAll()
        {
            var doctors = _doctorsStorage.GetAll();
            List<Appointment> appointments = new List<Appointment>();

                appointments.Add(new Appointment
                {
                    Id = Guid.NewGuid(),
                    Day = new DateTime(2025, 10, 22),
                    Doctor =
                    new Doctor
                    {
                        Id = doctors[0].Id,
                        Name = doctors[0].Name,
                    },
                    StartTime = new DateTime(8, 0 ,0 ),
                    Duration = TimeSpan.FromMinutes(60),
                    PatientName = "Маркин",
                    Status = "Не поддвержен"
                });
            appointments.Add(new Appointment
            {
                Id = Guid.NewGuid(),
                Day = new DateTime(2025, 10, 22),
                Doctor =
                   new Doctor
                   {
                       Id = doctors[0].Id,
                       Name = doctors[0].Name,
                   },
                StartTime = new DateTime(10, 0, 0),
                Duration = TimeSpan.FromMinutes(60),
                PatientName = "Аврамов",
                Status = "Не поддвержен"
            });
            appointments.Add(new Appointment
            {
                Id = Guid.NewGuid(),
                Day = new DateTime(2025, 10, 23),
                Doctor =
                  new Doctor
                  {
                      Id = doctors[1].Id,
                      Name = doctors[1].Name,
                  },
                StartTime = new DateTime(10, 0, 0),
                Duration = TimeSpan.FromMinutes(60),
                PatientName = "Аврамов",
                Status = "Не поддвержен"
            });
            appointments.Add(new Appointment
            {
                Id = Guid.NewGuid(),
                Day = new DateTime(2025, 10, 23),
                Doctor =
                  new Doctor
                  {
                      Id = doctors[0].Id,
                      Name = doctors[0].Name,
                  },
                StartTime = new DateTime(15, 0, 0),
                Duration = TimeSpan.FromMinutes(60),
                PatientName = "Аврамов",
                Status = "Не поддвержен"
            });
            appointments.Add(new Appointment
            {
                Id = Guid.NewGuid(),
                Day = new DateTime(2025, 10, 24),
                Doctor =
                  new Doctor
                  {
                      Id = doctors[0].Id,
                      Name = doctors[0].Name,
                  },
                StartTime = new DateTime(12, 0, 0),
                Duration = TimeSpan.FromMinutes(60),
                PatientName = "Лаврова",
                Status = "Не поддвержен"
            });
            appointments.Add(new Appointment
            {
                Id = Guid.NewGuid(),
                Day = new DateTime(2025, 10, 24),
                Doctor =
                  new Doctor
                  {
                      Id = doctors[1].Id,
                      Name = doctors[1].Name,
                  },
                StartTime = new DateTime(16, 0, 0),
                Duration = TimeSpan.FromMinutes(60),
                PatientName = "Игнатова",
                Status = "Не поддвержен"
            });

            return appointments;
        }



        public List<Appointment> GetByOneDay(DateTime day)
        {
            throw new NotImplementedException();
        }
    }
}
