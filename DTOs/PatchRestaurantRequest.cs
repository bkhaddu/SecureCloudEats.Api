using System.ComponentModel.DataAnnotations;

namespace SecureCloudEats.Api.DTOs;

public class PatchRestaurantRequest
{
    [MaxLength(150)]
    public string? Name { get; set; }

    [MaxLength(250)]
    public string? Address { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public bool? IsActive { get; set; }
}
