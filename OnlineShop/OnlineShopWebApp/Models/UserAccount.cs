
using OnlineShopWebApp.Areas.Admin.Models;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApp.Models
{
    public class UserAccount
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Не указан логин")]
        [DataType(DataType.EmailAddress)]
        [StringLength(30, MinimumLength = 5, ErrorMessage = "Длина логина от 5 до 30 символов")]
        [Display(Name = "Логин (Email)", Prompt = "Введите ваш email")]
        public string Login { get; set; }

        [Display(Name = "Фамилия пользователя", Prompt = "Введите вашу фамилию")]
        [Required(ErrorMessage = ("Не указана фамилия покупателя"))]
        [StringLength(25, MinimumLength = 2, ErrorMessage = "Длина имени от 2 до 25 символов")]

        public string SurName { get; set; }

        [Display(Name = "Имя пользователя", Prompt = "Введите ваше имя")]
        [Required(ErrorMessage = ("Не указано имя покупателя"))]
        [StringLength(25, MinimumLength = 2, ErrorMessage = "Длина имени от 2 до 25 символов")]
        public string Name { get; set; }
        public string Password { get; set; }
        [Display(Name = "Телефон пользователя", Prompt = "Ваш телефон")]
        [Required(ErrorMessage = "Не указан телефон покупателя")]
        [DataType(DataType.PhoneNumber)]
        [StringLength(16, MinimumLength = 5, ErrorMessage = "Телефон должен быть от 5 до 16 символов")]
        public string Phone { get; set; }
        public string Role { get; set; }
        public DateTime RegistrationDateTime { get; set; }

    }
}