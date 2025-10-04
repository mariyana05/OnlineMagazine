using Microsoft.AspNetCore.Mvc.Rendering;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.ViewModel
{
    public class ScheduleViewModel
    {
        // Для выбора врачей и смен (4 элемента)
        public List<DoctorShiftSelection> DoctorSelections { get; set; } = new List<DoctorShiftSelection>();

        // Сгенерированное расписание на месяц
        public List<DoctorDaySchedule> MonthlySchedule { get; set; } = new List<DoctorDaySchedule>();

        public int Year { get; set; }
        public int Month { get; set; }
        public SelectList ShiftsList { get; set; }  // список опций для выбора смены
    }
}
