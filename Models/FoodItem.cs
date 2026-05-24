using System.ComponentModel.DataAnnotations;

namespace SecureCloudEats.Api.Models;

public class FoodItem
{
    public int Id { get; set; }

    [Required]
    public int RestaurantId { get; set; }

    public Restaurant? Restaurant { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Category { get; set; } = string.Empty;

    [Range(1, 100000)]
    public decimal Price { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsAvailable { get; set; } = true;
}