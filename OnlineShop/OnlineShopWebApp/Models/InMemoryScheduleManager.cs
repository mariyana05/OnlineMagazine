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
        public List<Schedule> GetSchedulesByDate(DateTime date)
        {
            
            return _scheduleStorage.GetAll().Where(s => s.Day.Date == date.Date).ToList();
        }

        // Получить расписание конкретного врача на выбранную неделю
        public List<Schedule> GetSchedulesByDoctorForWeek(int doctorId, DateTime startDate)
        {
            DateTime endDate = startDate.AddDays(7);
            return _scheduleStorage.GetAll().Where(s =>
                s.Doctor.Id == doctorId
                && s.Day.Date >= startDate.Date
                && s.Day.Date < endDate.Date).ToList();
        }
    }
}
