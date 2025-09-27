
namespace OnlineShopWebApp.Models
{
    public static class DoctorsStorage
    {
        public static List<Doctor> Doctors = new List<Doctor>()
        {

            new Doctor { Id = 1, Name = "Иванов" },
            new Doctor { Id = 2, Name = "Петров" },
            new Doctor { Id = 3, Name = "Сидоров" },
            new Doctor { Id = 4, Name = "Кузнецова" }

        };
        public static Doctor? GetById(int id)
        {
           return Doctors.FirstOrDefault (x => x.Id == id);
        }
        public static List<Doctor> GetAll()
        {
            return Doctors;
        }

    }
}
