using System;
namespace OnlineShopWebApp.Models
{
    public class Shift
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan Duration { get; set; }
        public TimeSpan EndTime => StartTime + Duration;

        public TimeSpan DefaultSlot = TimeSpan.FromMinutes(60);
        public Shift() { }

    }
} 
   
   
    
