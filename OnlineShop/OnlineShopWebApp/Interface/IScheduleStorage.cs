using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IScheduleStorage
    {
        List<Schedule> GetAll();
        Schedule GetSchedulesByDate(DateTime date);
        List<Schedule> GetSchedulesByDoctorForWeek(int doctorId, DateTime startDate);
        List<DaySchedule> GetSchedulesByMonth(DaySchedule input);
    }
}