 using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApp.Models
{
    public class CreateSchedule
    {
        [Display(Name = "Дата начала расписания", Prompt = "Укажите дату")]
        [Required(ErrorMessage = "Не указана дата начала расписания")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
        [Display(Name = "Дата окончания расписания", Prompt = "Укажите дату")]
        [Required(ErrorMessage = "Не указана дата окончания расписания")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
        [Required]
        public List<Doctor> Doctors { get; set; }
        [ValidateNever]
        public Shift shiftName { get; set; }
        [ValidateNever]
        public List<SelectListItem> ShiftSelectLists { get; set; }
        public CreateSchedule() { }
    }
}
