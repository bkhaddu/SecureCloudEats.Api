using System.ComponentModel.DataAnnotations;

namespace SecureCloudEats.Api.DTOs
{
    public class CreateTrackingRequest
    {
        [Required]
        public int OrderId { get; set; }

        [Range(-90, 90)]
        public decimal PickupLatitude { get; set; }
        [Range(-180, 180)]
        public decimal PickupLongitude { get; set; }

        [Range(-90, 90)]
        public decimal DropLatitude { get; set; }
        [Range(-180, 180)]
        public decimal DropLongitude { get; set; }
    }

    public class UpdateTrackingRequest
    {
        [Required]
        public int OrderId { get; set; }

        [Range(-90, 90)]
        public decimal CurrentLatitude { get; set; }
        [Range(-180, 180)]
        public decimal CurrentLongitude { get; set; }

        [Required]
        [RegularExpression("^(Order Placed|Paid|Preparing|Out for Delivery|Delivered|Cancelled)$")]
        public string Status { get; set; } = string.Empty;
    }
}
