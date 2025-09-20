using System;
using System.Collections.Generic;

namespace OnlineShopWebApp.Models
{
    public class Doctor
    {
        public enum ShiftType
        {
            FirstShift,
            SecondShift
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public ShiftType Shift { get; set; } // Добавляем поле для смены
        public List<ScheduleEntry> Schedule {  get; set; } = new List<ScheduleEntry>();

        public List<string> GetShiftSchedule()
        {
            var intervals = new List<string>();
            TimeSpan start;
            int count;

            if (Shift == ShiftType.FirstShift)
            {
                start = new TimeSpan(8, 0, 0);
                count = 8;
            }
            else
            { 
                start = new TimeSpan(14, 0, 0);
                count = 8;
            }
            for (int i = 0; i < count; i++)
            {
                var from = start.Add(new TimeSpan(i, 0, 0));
                var to = start.Add(new TimeSpan(i + 1, 0, 0));
                intervals.Add($"{from:hh\\:mm} - {to:hh\\:mm}");
            }
            return intervals;
        }



    }
    
}
