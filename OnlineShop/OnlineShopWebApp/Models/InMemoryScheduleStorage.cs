using OnlineShopWebApp.Interface;
namespace OnlineShopWebApp.Models
{
    public class InMemoryScheduleStorage : IScheduleStorage
    {
        private readonly IDoctorsStorage _doctorsStorage;
        private readonly IAppointmentsStorage _appointmentsStorage;

        public InMemoryScheduleStorage(IDoctorsStorage doctorsStorage, IAppointmentsStorage appointmentsStorage)
        {
            _doctorsStorage = doctorsStorage;
            _appointmentsStorage = appointmentsStorage;
        }
        public List<DaySchedule> GetAll()
        {
            var doctors = _doctorsStorage.GetAll();
            var schedules = new List<DaySchedule>();

            schedules.Add(new DaySchedule
            {
                Day = new DateTime(2025, 12, 23),
                Doctors = new List<Doctor>()
                {
                    new Doctor
                    {
                       Id = doctors[0].Id,
                       Name = doctors[0].Name,
                       Shift = new Shift
                       {
                           StartTime = TimeSpan.FromHours(8),
                           Duration = TimeSpan.FromHours(8)
                       },
                       Appointments = _appointmentsStorage.GetByDateAndDoctor(doctors[0].Id, new DateTime(2025, 10, 22))
                    },
                    new Doctor
                    {
                        Id = doctors[1].Id,
                        Name = doctors[1].Name,
                        Shift = new Shift
                        {
                           StartTime = TimeSpan.FromHours(14),
                           Duration = TimeSpan.FromHours(8)
                        },
                        Appointments = _appointmentsStorage.GetByDateAndDoctor(doctors[0].Id, new DateTime(2025, 10, 22))
                    }
                }
            });

            schedules.Add(new DaySchedule
            {
                Day = new DateTime(2025, 12, 24),
                Doctors = new List<Doctor>
                {
                    new Doctor
                    {
                        Id = doctors[0].Id,
                        Name = doctors[0].Name,
                        Shift = new Shift
                        {
                            StartTime = TimeSpan.FromHours(14),
                            Duration = TimeSpan.FromHours(8)
                        },
                         Appointments = _appointmentsStorage.GetByDateAndDoctor(doctors[0].Id, new DateTime(2025, 10, 23))
                    },

                    new Doctor
                    {
                        Id = doctors[1].Id,
                        Name = doctors[1].Name,
                        Shift = new Shift
                        {
                            StartTime = TimeSpan.FromHours(8),
                            Duration = TimeSpan.FromHours(8)
                        },
                         Appointments = _appointmentsStorage.GetByDateAndDoctor(doctors[0].Id, new DateTime(2025, 10, 23))
                    }
                }
            });
            schedules.Add(new DaySchedule
            {
                Day = new DateTime(2025, 12, 25),
                Doctors = new List<Doctor>
                {
                    new Doctor
                    {
                        Id = doctors[0].Id,
                        Name = doctors[0].Name,
                        Shift = new Shift
                        {
                         StartTime = TimeSpan.FromHours(8),
                         Duration = TimeSpan.FromHours(8)
                        },
                         Appointments = _appointmentsStorage.GetByDateAndDoctor(doctors[0].Id, new DateTime(2025, 10, 24))
                    },

                    new Doctor
                    {
                        Id = doctors[1].Id,
                        Name = doctors[1].Name,
                        Shift = new Shift
                        {
                         StartTime = TimeSpan.FromHours(14),
                         Duration = TimeSpan.FromHours(8)
                        },
                         Appointments = _appointmentsStorage.GetByDateAndDoctor(doctors[0].Id, new DateTime(2025, 10, 24))
                    }
                }
            });

            return schedules;
        }

       

        //Получить расписание всех врачей на выбранную дату
        public DaySchedule GetSchedulesByDate(DateTime date)
        {
            return GetAll().SingleOrDefault(s => s.Day.Date == date.Date);
        }
        public List<DaySchedule> GetSchedulesByMonth(CreateSchedule input)
        {
            List<DaySchedule> scheduleList = new List<DaySchedule>();
            // Получаем количество дней в интервале
            int totalDays = (input.EndDate - input.StartDate).Days + 1;
            // Копируем исходный список врачей, каждому врачю нужно хранить смену на каждый день
            var doctors = input.Doctors.Select(d => new Doctor
            {
                Id = d.Id,
                Name = d.Name,
                ShiftName = d.ShiftName // выбранная смена на первый день (входные данные)
            }).ToList();
            for (int dayIndex = 0; dayIndex < totalDays; dayIndex++)
            {
                DateTime currentDate = input.StartDate.AddDays(dayIndex);
                DayOfWeek dayOfWeek = currentDate.DayOfWeek;

                foreach (var doctor in doctors)
                {
                    // Выходной в воскресенье — смена отсутствует (например ShiftId = 0 или null)
                    if (dayOfWeek == DayOfWeek.Sunday)
                    {
                        doctor.ShiftName = "В"; // или null, если поле nullable int
                        continue;
                    }

                    // Суббота — у всех первая смена
                    if (dayOfWeek == DayOfWeek.Saturday)
                    {
                        doctor.ShiftName = "Первая смена";
                        continue;
                    }

                    if (dayIndex > 0)
                    {
                        // Понедельник и правило про пятницу
                        if (dayOfWeek == DayOfWeek.Monday)
                        {
                            var prevFriday = currentDate.AddDays(-3);
                            var fridaySchedule = scheduleList.LastOrDefault(s => s.Day == prevFriday);
                            var fridayDoctor = fridaySchedule?.Doctors.FirstOrDefault(d => d.Id == doctor.Id);

                            if (fridayDoctor != null && fridayDoctor.ShiftName == "Первая смена")
                            {
                                doctor.ShiftName = "Вторая смена";
                                continue;
                            }
                        }

                        // Чередование смен на остальные дни, кроме субботы и воскресенья
                        doctor.ShiftName = doctor.ShiftName == "Первая смена" ? "Вторая смена" : "Первая смена";
                    }
                }

                scheduleList.Add(new DaySchedule
                {
                    Day = currentDate,
                    Doctors = doctors.Select(d => new Doctor
                    {
                        Id = d.Id,
                        Name = d.Name,
                        ShiftName = d.ShiftName
                    }).ToList(),
                });
            }
            return scheduleList;
        }

    }
}
