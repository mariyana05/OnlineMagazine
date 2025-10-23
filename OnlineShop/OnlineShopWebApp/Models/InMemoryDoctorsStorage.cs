using Microsoft.AspNetCore.Mvc.Rendering;
using OnlineShopWebApp.Interface;
namespace OnlineShopWebApp.Models

{
    public class InMemoryDoctorsStorage : IDoctorsStorage
    {
        private List<Doctor> Doctors = new List<Doctor>()
        {

            new Doctor { Id = Guid.Parse("3f7a8e2c-4bde-4f19-9bf9-2c5fda491f6d"), Name = "Иванов" },
            new Doctor { Id = Guid.Parse("7c921e9a-0f3e-44e4-968e-1b2af8b9d541"), Name = "Петров" },
            new Doctor { Id = Guid.Parse("e7115d92-3bda-4b33-b732-2e8f0e2c2748"), Name = "Сидоров" },
            new Doctor { Id = Guid.Parse("58d36ea7-f895-43b1-9a8f-cc546659d324"), Name = "Кузнецова" }

        };        

        public Doctor? GetById(Guid id)
        {
            return Doctors.FirstOrDefault(x => x.Id == id);
        }
        public List<Doctor> GetAll()
        {
            return Doctors;
        }

    }
}
