using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApp.Models
{
    public class Authorization
    {
        [Required(ErrorMessage = "Введите логин")]
        [EmailAddress(ErrorMessage = "Неверный формат email")]
        [StringLength(30, MinimumLength = 5, ErrorMessage = "Длина логина от 5 до 30 символов")]
        [Display(Name = "Логин (Email)", Prompt = "Введите ваш email")]
        [DataType(DataType.EmailAddress)]
        public string Login { get; set; }
        [Required(ErrorMessage = "Введите пароль")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Длина пароля от 6 до 50 символов")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль", Prompt = "Введите ваш пароль")]
        public string Password { get; set; }
        [ValidateNever]
        public string? ReturnUrl { get; set; } = "/";

        [Required]
        [Display(Name = "Запомнить меня")]
        public bool IsRememberMe { get; set; }
        public string? PendingReviewProductId { get; set; }
        public string? PendingReviewJson { get; set; }
    }
}
