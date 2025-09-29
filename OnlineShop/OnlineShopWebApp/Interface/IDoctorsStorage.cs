using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IDoctorsStorage
    {
       List<Doctor> GetAll();
       Doctor? GetById(int id);
    }
}