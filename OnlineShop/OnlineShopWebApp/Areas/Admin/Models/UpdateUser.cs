using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApp.Areas.Admin.Models
{
    public class UpdateUser
    {
        public string Login { get; set; }

        [Display(Name = "Фамилия пользователя", Prompt = "Введите вашу фамилию")]
        [Required(ErrorMessage = ("Не указана фамилия покупателя"))]
        [StringLength(25, MinimumLength = 2, ErrorMessage = "Длина имени от 2 до 25 символов")]
        public string SurName { get; set; }

        [Display(Name = "Имя пользователя", Prompt = "Введите ваше имя")]
        [Required(ErrorMessage = ("Не указано имя покупателя"))]
        [StringLength(25, MinimumLength = 2, ErrorMessage = "Длина имени от 2 до 25 символов")]
        public string Name { get; set; }

        [Display(Name = "Телефон пользователя", Prompt = "Ваш телефон")]
        [Required(ErrorMessage = "Не указан телефон покупателя")]
        [DataType(DataType.PhoneNumber)]
        [StringLength(16, MinimumLength = 5, ErrorMessage = "Телефон должен быть от 5 до 16 символов")]
        public string PhoneNumber { get; set; }
       
    }
}
