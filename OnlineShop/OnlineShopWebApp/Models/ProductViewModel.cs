using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApp.Models
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        [Display(Name = "Наименование товара", Prompt = "Наименование товара")]
        [Required(ErrorMessage = "Не указано наименование товара")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Длина строки от {2} до {1} символов")]
        public string Name { get; set; }
        [Display(Name = "Цена товара", Prompt = "Цена товара")]
        [Required(ErrorMessage = "Не указана цена товара")]
        [Range(0, 1000000, ErrorMessage = "Цена товара должна быть в диапазоне от {1} до {2} рублей")]
        public decimal Cost { get; set; }
        [MaxLength(4096, ErrorMessage = "Максимальная длина описания товара {1} символов")]
        public string? Description { get; set; }
        public string? PhotoPath { get; init; } = "/img/imgDoctor.jpg";
        [Display(Name = "Отзывы")]
        public List<Feedback> Reviews { get; set; } = new();
        [Display(Name = "Средний рейтинг")]
        public decimal AverageRating { get; set; }
        // Модель для формы отзыва
        [Display(Name = "Новый отзыв")]
        public AddReviewViewModel AddReview { get; set; } = new();
        public bool IsPendingReview { get; set; }

    }

}
