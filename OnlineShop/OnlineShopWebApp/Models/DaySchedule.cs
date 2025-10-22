using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApp.Models
{
    public class DaySchedule
    {
        [Display(Name = "Начальная дата расписания", Prompt = "Укажите дату")]
        [Required(ErrorMessage = "Укажите начальную дату расписания")]
        [DataType(DataType.Date)]        
        public DateTime StartDate { get; set; }
        [Display(Name = "Продолжительность расписания", Prompt = "Укажите дату")]
        [Required(ErrorMessage = "Укажите продолжительность расписания")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
        [Required]
        public List<Doctor> Doctors { get; set; }
        [ValidateNever]
        public List<SelectListItem> ShiftSelectLists { get; set; }
        public DaySchedule() { }

    }
}
