using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IAppointmentsStorage
    {
        List<Appointment> GetAll();
        List<Appointment> GetByOneDay(DateTime day);
        List<Appointment> GetByDateAndDoctor(Guid id, DateTime dateTime);
        
    }
}
