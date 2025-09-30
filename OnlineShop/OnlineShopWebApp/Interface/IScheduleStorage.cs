using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IScheduleStorage
    {
        List<Schedule> GetAll();
    }
}