using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApp.Models
{
    public class DaySchedule
    {
        public DateTime Day { get; set; }
        public List<Doctor> Doctors { get; set; }        
        
    }
}
