using System.ComponentModel.DataAnnotations;

namespace SecureCloudEats.Api.Models;

public class PaymentLog
{
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }

    public Order? Order { get; set; }

    [MaxLength(100)]
    public string RazorpayOrderId { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? RazorpayPaymentId { get; set; }

    [MaxLength(40)]
    public string Status { get; set; } = "Created";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}