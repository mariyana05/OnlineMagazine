using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // Для DisplayAttribute
namespace OnlineShopWebApp.Models
{  

    namespace YourMvcApp.Models
    {
        public enum ShiftType
        {
            [Display(Name = "Первая смена")]
            FirstShift,
            [Display(Name = "Вторая смена")]
            SecondShift
        }
        public class Doctor
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public ShiftType Shift { get; set; } // Добавляем поле для смены
            public List<ScheduleEntry> Schedule { get; set; }
        }

        public class ScheduleEntry
        {
            public DateTime AppointmentTime { get; set; }
            public string Description { get; set; }
        }
    }


}
