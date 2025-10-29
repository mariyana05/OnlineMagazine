using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApp.Models

{
    public class OrderViewModel
    {
        public Guid Id { get; set; }

        [ValidateNever]
        public string UserId { get; set; }

        [ValidateNever]
        public List<CartItemViewModel> Items { get; set; }

        [Required]
        public DeliveryUserViewModel DeliveryUser { get; set; }

        [ValidateNever]
        public DateTime CreationDateTime { get; set; }

        public decimal? TotalCost => Items?.Sum(item => item.Cost);

        public int? ItemsQuantity => Items?.Sum(item => item.Quantity);

        public OrderStatusViewModel Status { get; set; }
    }
}
