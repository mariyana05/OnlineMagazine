using System;

namespace OnlineShop.Db.Models
{
    public class DeliveryUser
    {        
        public Guid Id { get; set; }        
        public string SurName { get; set; }        
        public string Name { get; set; }
        public string Address {  get; set; }
        public string Phone { get; set; }        
        //[DateRange]
        public DateTime Date {  get; set; } = DateTime.Now;       
        public string? Comment { get; set; }
    }
}
