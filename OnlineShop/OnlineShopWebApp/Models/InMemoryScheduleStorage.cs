
//namespace OnlineShopWebApp.Models
//{
////    public class InMemoryScheduleStorage : IScheduleStorage
//    {
//        //private readonly IDoctorsStorage _doctorsStorage;
//        //private List<Doctor> doctors;
//        //private List<Schedule> schedules;

//        //public InMemoryScheduleStorage(IDoctorsStorage doctorsStorage)
//        //{
//        //    _doctorsStorage = doctorsStorage;
//        //    doctors = _doctorsStorage.GetAll();
        public InMemoryScheduleStorage(IDoctorsStorage doctorsStorage)
        {
            _doctorsStorage = doctorsStorage;
            doctors = _doctorsStorage.GetAll();
        }

//        //    var doctor1 = new Doctor
//        //    {
//        //        Name = "sdfsdf",
//        //        Shift = Shift.MorningShift,
//        //        Appointments = new List<Appointment>
//        //        {
//        //            new Appointment 
//        //            { 
//        //                Time = DateTime.Today.AddHours(9),
//        //                Duration = TimeSpan.FromHours(1),
//        //                PatientName = "Пациент 1", 
//        //                Status = "Записан" 
//        //            },
//        //            new Appointment { Time = DateTime.Today.AddHours(10).AddMinutes(30), PatientName = "Пациент 2", Status = "Записан" }
//        //        }
//        //    };
        //    var doctor1 = new Doctor
        //    {
        //        Name = "Иванов Иван Иванович",
        //        Shift = Shift.MorningShift,
        //        Appointments = new List<Appointment>
        //        {
        //            new Appointment
        //            {
        //                Time = DateTime.Today.AddHours(9),
        //                Duration = TimeSpan.FromHours(1),
        //                PatientName = "Пациент 1",
        //                Status = "Записан"
        //            },
        //            new Appointment { Time = DateTime.Today.AddHours(10).AddMinutes(30), PatientName = "Пациент 2", Status = "Записан" }
        //        }
        //    };

        //    var doctor2 = new Doctor
        //    {

        //        Name = "Петров Петр Петрович",
        //        Shift = Shift.EveningShift,
        //        Appointments = new List<Appointment>
        //        {
        //            new Appointment { Time = DateTime.Today.AddHours(9), PatientName = "Пациент 1", Status = "Записан" },
        //            new Appointment { Time = DateTime.Today.AddHours(10).AddMinutes(30), PatientName = "Пациент 2", Status = "Записан" }
        //        }
        //    };

        //    schedules = new List<Schedule>()
        //    {
        //        new Schedule {Day = new DateTime(2025, 10, 20), Doctors = [doctor1, doctor2] },
        //        new Schedule {Day = new DateTime(2025, 10, 21), Doctors = [doctor1, doctor2] },
        //        new Schedule {Day = new DateTime(2025, 10, 22), Doctors = [doctor1, doctor2] },
        //        new Schedule {Day = new DateTime(2025, 10, 23), Doctors = [doctor1, doctor2] },
        //        new Schedule {Day = new DateTime(2025, 10, 24), Doctors = [doctor1, doctor2] },
        //        new Schedule {Day = new DateTime(2025, 10, 25), Doctors = [doctor1, doctor2] },
        //    };
        //}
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

        public List<DaySchedule> GetSchedulesByMonth(DaySchedule input)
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
                            var fridaySchedule = scheduleList.LastOrDefault(s => s.StartDate == prevFriday);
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
                    StartDate = currentDate,
                    EndDate = currentDate,
                    Doctors = doctors.Select(d => new Doctor
                    {
                        Id = d.Id,
                        Name = d.Name,
                        ShiftName = d.ShiftName
                    }).ToList(),
                    ShiftSelectLists = input.ShiftSelectLists
                });
            }

            return scheduleList;
        }

           
    }
}
