using System.ComponentModel.DataAnnotations;

namespace SecureCloudEats.Api.DTOs
{
    public class CreateOrderRequest
    {
        [Required]
        public int RestaurantId { get; set; }

        [Required]
        public List<CreateOrderItemRequest> Items { get; set; } = new();

        [Required, MaxLength(300)]
        public string DeliveryAddress { get; set; } = string.Empty;

        [Required, MaxLength(120)]
        public string DeliveryCity { get; set; } = string.Empty;

        [Required, MaxLength(120)]
        public string DeliveryState { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string DeliveryPostalCode { get; set; } = string.Empty;

        [Required, MaxLength(120)]
        public string DeliveryCountry { get; set; } = string.Empty;

        [Required]
        public decimal DeliveryLatitude { get; set; }

        [Required]
        public decimal DeliveryLongitude { get; set; }
    }

    public class CreateOrderItemRequest
    {
        [Required]
        public int FoodItemId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}