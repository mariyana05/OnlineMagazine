
namespace OnlineShopWebApp.Models
{
    public static class DoctorsStorage
    {
        public static List<Doctor> Doctors = new List<Doctor>()
        {            
        
            new Doctor { Id = 1, Name = "Иван Иванов", Shift = Doctor.ShiftType.FirstShift },
            new Doctor { Id = 2, Name = "Петр Петров", Shift = Doctor.ShiftType.FirstShift },
            new Doctor { Id = 3, Name = "Сергей Сергеев", Shift = Doctor.ShiftType.SecondShift },
            new Doctor { Id = 4, Name = "Алексей Алексеев", Shift = Doctor.ShiftType.SecondShift }
        
        };
        public static Doctor? GetById(int id)
        {
           return Doctors.FirstOrDefault (x => x.Id == id);
        }

    }
}
