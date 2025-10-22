using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OnlineShopWebApp.Models
{
    public class CreateSchedule
    {
        public List<Doctor> Doctors { get; set; }        
        public List<SelectListItem> ShiftSelectLists { get; set; }
    }
}
