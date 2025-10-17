using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApp.Areas.Admin.Models
{
    public class Role
    {
        public Guid Id { get; set; }
        [Display(Name = "Название роли", Prompt = "Название роли")]
        [Required(ErrorMessage = "Не указано название роли")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Длина строки от {2} до {1}")]
        public string Name { get; set; }
        
    }
}
