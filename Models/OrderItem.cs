using System.ComponentModel.DataAnnotations;

namespace SecureCloudEats.Api.Models;

public class OrderItem
{
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }

    public Order? Order { get; set; }

    [Required]
    public int FoodItemId { get; set; }

    public FoodItem? FoodItem { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}