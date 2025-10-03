using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IScheduleManager
    {
        Schedule GetSchedulesByDate(DateTime date);
        List<Schedule> GetSchedulesByDoctorForWeek(int doctorId, DateTime startDate);
    }
}