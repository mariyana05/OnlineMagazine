using System;
namespace OnlineShopWebApp.Models
{
    public class Shift
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan Duration { get; set; }
        public TimeSpan EndTime => StartTime + Duration;

        public TimeSpan DefaultSlot = TimeSpan.FromMinutes(60);
        
        public Shift() {}

        public static Shift MorningShift = new Shift
        {
            Name = "Утро",
            StartTime = new TimeSpan(8, 0, 0),
            Duration = new TimeSpan(6, 0, 0)
        };

    // Выбор врача со сменой
    public class DoctorShiftSelection
    {
        public string DoctorName { get; set; } = "";
        public string SelectedShift { get; set; } = "Первая смена"; // значение из Shift.Name
    }

    // Расписание врача на день
    public class DoctorDaySchedule
    {
        public string DoctorName { get; set; } = "";
        public DateTime Date { get; set; }
        public string Shift { get; set; } = "";
    }
    //public class Shift
    //{
    //    public string Name { get; set; }
    //    public TimeSpan StartTime { get; set; }
    //    public TimeSpan Duration { get; set; }
    //    public TimeSpan EndTime => StartTime + Duration;

    //    public TimeSpan DefaultSlot = TimeSpan.FromMinutes(60);

    //    public static Shift MorningShift = new Shift
    //    {
    //        Name = "Утро",
    //        StartTime = new TimeSpan(8, 0, 0),
    //        Duration = new TimeSpan(6, 0, 0)
    //    };

    //    public static Shift EveningShift = new Shift
    //    {
    //        Name = "Вечер",
    //        StartTime = new TimeSpan(15, 0, 0),
    //        Duration = new TimeSpan(6, 0, 0)
    //    };

    //    public List<AppointmentInfo> GetScheduleWithAppointments(List<Appointment> appointments, TimeSpan defaultAppointmentDuration)
    //    {
    //        var schedule = new List<AppointmentInfo>();

    //        DateTime shiftStart = DateTime.Today + StartTime; // дата + время начала смены
    //        DateTime shiftEnd = DateTime.Today + EndTime;

    //        DateTime current = shiftStart;

    //        // Сортируем записи по времени
    //        var sortedAppointments = appointments.OrderBy(a => a.Time).ToList();

    //        foreach (var appt in sortedAppointments)
    //        {
    //            // Если есть свободное время между current и началом записи
    //            if (current < appt.Time)
    //            {
    //                var freeTimeSpan = appt.Time - current;
    //                while (freeTimeSpan > TimeSpan.Zero)
    //                {
    //                    var slotDuration = freeTimeSpan >= defaultAppointmentDuration ? defaultAppointmentDuration : freeTimeSpan;
    //                    schedule.Add(new AppointmentInfo
    //                    {
    //                        Time = current.TimeOfDay,
    //                        Appointment = null
    //                    });
    //                    current = current.Add(slotDuration);
    //                    freeTimeSpan -= slotDuration;
    //                }
    //            }

    //            // Добавляем саму запись
    //            schedule.Add(new AppointmentInfo
    //            {
    //                Time = appt.Time.TimeOfDay,
    //                Appointment = appt
    //            });

    //            current = appt.Time + (appt.Duration != TimeSpan.Zero ? appt.Duration : defaultAppointmentDuration);
    //        }

    //        // Если остался свободный интервал после последней записи до конца смены
    //        while (current < shiftEnd)
    //        {
    //            var freeTimeSpan = shiftEnd - current;
    //            var slotDuration = freeTimeSpan >= defaultAppointmentDuration ? defaultAppointmentDuration : freeTimeSpan;
    //            schedule.Add(new AppointmentInfo
    //            {
    //                Time = current.TimeOfDay,
    //                Appointment = null
    //            });
    //            current = current.Add(slotDuration);
    //        }

    //        return schedule;
    //    }
    //}
}
