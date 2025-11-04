using System.ComponentModel.DataAnnotations;
using OnlineShopWebApp.Helpers;

namespace OnlineShopWebApp.Models
{
    public class DeliveryUserViewModel
    {        
        public Guid Id { get; set; }
        [Required(ErrorMessage =("Не указана фамилия покупателя"))]
        [StringLength(25, MinimumLength = 2, ErrorMessage = "Длина имени от 2 до 25 символов")]
        [Display(Name = "Фамилия покупателя", Prompt = "Введите вашу фамилию")]
        public string SurName { get; set; }

        [Required(ErrorMessage = ("Не указано имя покупателя"))]
        [StringLength(25, MinimumLength = 2, ErrorMessage = "Длина имени от 2 до 25 символов")]
        [Display(Name = "Имя покупателя", Prompt = "Введите ваше имя")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Не указан адрес доставки")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Длина адреса от 5 до 100 символов")]
        [Display(Name = "Адрес доставки", Prompt = "Ваш адрес")]
        public string Address {  get; set; }
        [Display(Name = "Телефон", Prompt = "Ваш телефон")]
        [Required(ErrorMessage = "Не указан телефон покупателя")]
        [DataType(DataType.PhoneNumber)]
        [StringLength(16, MinimumLength = 5, ErrorMessage = "Телефон должен быть от 5 до 16 символов")]
        public string Phone { get; set; }
        [Display(Name = "Дата доставки")]
        [Required(ErrorMessage = "Не указана дата доставки")]
        [DataType(DataType.Date)]

        [DateRange]
        public DateTime Date {  get; set; }

        [Display(Name = "Комментарий", Prompt = "Ваш комментарий")]
        [MaxLength(516, ErrorMessage = "Максимальная длина комментария 516 символов")]
        public string? Comment { get; set; }
    }
}
