using System;
using System.Collections.Generic;
namespace OnlineShopWebApp.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Shift { get; set; } // Добавляем поле для смены
        public List<ScheduleEntery> Schedule {  get; set; } = new List<ScheduleEntery>();



        public List<string> GetShiftSchedule(int shift)
        {
            var schedule = new List<string>();
            int beginningWorkingHours = shift == 1 ? 8 : 14;            

            for (int i = beginningWorkingHours; i < 8; i++)
            {
               string timeInterval = $"{i}:00 - {i + 1}:00";
               schedule.Add(timeInterval);
            }
            return schedule;
        }



    }
    
}
