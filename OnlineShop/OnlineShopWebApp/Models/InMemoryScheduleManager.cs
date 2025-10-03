using OnlineShopWebApp.Interface;


namespace OnlineShopWebApp.Models
{
    public class InMemoryScheduleManager : IScheduleManager
    {
        private readonly IScheduleStorage _scheduleStorage;

        public InMemoryScheduleManager(IScheduleStorage scheduleStorage)
        {
            _scheduleStorage = scheduleStorage;
        }

        // Получить расписание всех врачей на выбранную дату
        public Schedule GetSchedulesByDate(DateTime date)
        {

            return _scheduleStorage.GetAll().SingleOrDefault(s => s.Day.Date == date.Date);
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
