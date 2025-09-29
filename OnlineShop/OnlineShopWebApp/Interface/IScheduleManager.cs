using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IScheduleManager
    {
        List<Schedule> GetSchedulesByDate(DateTime date);
        List<Schedule> GetSchedulesByDoctorForWeek(int doctorId, DateTime startDate);
    }
}