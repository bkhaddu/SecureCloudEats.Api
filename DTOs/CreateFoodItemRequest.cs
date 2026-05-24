using System.ComponentModel.DataAnnotations;

namespace SecureCloudEats.Api.DTOs;

public class CreateFoodItemRequest
{
    [Required]
    public int RestaurantId { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Category { get; set; } = string.Empty;

    [Range(1, 100000)]
    public decimal Price { get; set; }

    public string? ImageUrl { get; set; }
}