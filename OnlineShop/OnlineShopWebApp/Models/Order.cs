using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace OnlineShopWebApp.Models

{
    public class Order
    {        
        public Guid Id { get; set; }

        [ValidateNever]
        [AllowNull]
        public string UserId { get; set; }

        [ValidateNever]
        [AllowNull]
        public List<CartItem> Items { get; set; }
        public DeliveryUser DeliveryUser  { get; set; }
        public DateTime CreationDateTime { get; set; }
        public TimeSpan CreationTime { get; set; }
        public decimal? TotalCost => Items?.Sum(item => item.Cost);

        [Required]
        public OrderStatus Status {  get; set; }
    }
}
