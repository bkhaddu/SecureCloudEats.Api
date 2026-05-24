using System.ComponentModel.DataAnnotations;

namespace SecureCloudEats.Api.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        public AppUser? User { get; set; }

        [Required]
        public int RestaurantId { get; set; }

        public Restaurant? Restaurant { get; set; }

        public decimal TotalAmount { get; set; }

        [Required, MaxLength(40)]
        public string Status { get; set; } = "Created";

        [MaxLength(100)]
        public string? RazorpayOrderId { get; set; }

        [MaxLength(100)]
        public string? RazorpayPaymentId { get; set; }

        public bool IsPaid { get; set; } = false;

        [MaxLength(300)]
        public string DeliveryAddress { get; set; } = string.Empty;

        [MaxLength(120)]
        public string DeliveryCity { get; set; } = string.Empty;

        [MaxLength(120)]
        public string DeliveryState { get; set; } = string.Empty;

        [MaxLength(30)]
        public string DeliveryPostalCode { get; set; } = string.Empty;

        [MaxLength(120)]
        public string DeliveryCountry { get; set; } = string.Empty;

        public decimal DeliveryLatitude { get; set; }

        public decimal DeliveryLongitude { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}