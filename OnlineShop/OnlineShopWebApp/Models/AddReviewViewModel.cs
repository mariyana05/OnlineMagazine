using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApp.Models
{
    public class AddReviewViewModel
    {
        public int ProductId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        [StringLength(1000, MinimumLength = 10)]
        public string Text { get; set; } = string.Empty;
    }
}
