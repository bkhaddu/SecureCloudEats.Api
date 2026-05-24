using System.ComponentModel.DataAnnotations;

namespace SecureCloudEats.Api.Models
{
    public class DeliveryTracking
    {
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }

        public Order? Order { get; set; }

        public decimal PickupLatitude { get; set; }
        public decimal PickupLongitude { get; set; }

        public decimal DropLatitude { get; set; }
        public decimal DropLongitude { get; set; }

        public decimal CurrentLatitude { get; set; }
        public decimal CurrentLongitude { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Order Placed";

        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}