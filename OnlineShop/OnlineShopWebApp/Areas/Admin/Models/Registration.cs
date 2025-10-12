using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApp.Areas.Admin.Models
{
    public class Registration
    {
        [Required(ErrorMessage = "Не указан логин")]
        [DataType(DataType.EmailAddress)]
        [StringLength(30,MinimumLength = 5, ErrorMessage = "Длина логина от 5 до 30 символов")]
        [Display(Name = "Логин (Email)", Prompt = "Введите ваш email")]
        public string Login { get; set; }
        [Required(ErrorMessage = "Не указан пароль")]
        [DataType(DataType.Password)]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Длина логина от 6 до 50 символов")]
        [Display(Name = "Пароль", Prompt = "Ваш пароль")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Не указан повторный пароль")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Пароли не совпадают")]
        [Display(Name = "Подтвердите пароль", Prompt = "Подтвердите пароль")]
        public string СonfirmationPassword { get; set; }
    }
}
