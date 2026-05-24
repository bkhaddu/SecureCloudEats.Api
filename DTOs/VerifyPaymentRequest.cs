using System.ComponentModel.DataAnnotations;

namespace SecureCloudEats.Api.DTOs;

public class VerifyPaymentRequest
{
    [Required]
    public int LocalOrderId { get; set; }

    [Required]
    public string RazorpayOrderId { get; set; } = string.Empty;

    [Required]
    public string RazorpayPaymentId { get; set; } = string.Empty;

    [Required]
    public string RazorpaySignature { get; set; } = string.Empty;
}