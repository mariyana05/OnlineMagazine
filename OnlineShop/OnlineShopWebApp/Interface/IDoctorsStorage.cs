using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IDoctorsStorage
    {
        Doctor? GetById(Guid id);
        List<Doctor> GetAll();
    }
}