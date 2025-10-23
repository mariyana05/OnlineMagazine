using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IScheduleStorage
    {
        DaySchedule GetSchedulesByDate(DateTime date);
        List<DaySchedule> GetSchedulesByMonth(CreateSchedule input);
    }
}