using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApp.Models
{
    public class AddReviewViewModel
    {
        public int ProductId { get; set; }

        [Range(1, 5, ErrorMessage = "Оценка должна быть от 1 до 5")]
        [Required(ErrorMessage = "Выберите оценку")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Текст отзыва обязателен")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Текст отзыва от 10 до 1000 символов")]
        public string Text { get; set; } = string.Empty;
    }
}
