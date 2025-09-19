   namespace OnlineShopWebApp.Models
   {               
        public static class ShiftTimeHelper
        {
        public enum ShiftType
        {
            FirstShift,
            SecondShift
        }

        private static readonly Dictionary<ShiftType, string> ShiftTimes = new Dictionary<ShiftType, string>
        {
            { ShiftType.FirstShift, "08:00 - 14:00" },
            { ShiftType.SecondShift, "14:00 - 20:00" }
        };
            public static string GetShiftTime(ShiftType shift)
            {
                return ShiftTimes.TryGetValue(shift, out var time) ? time : "Неизвестно";
            }
        }
    
   }
