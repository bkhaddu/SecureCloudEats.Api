namespace SecureCloudEats.Api.DTOs;

public class CreateRazorpayOrderResponse
{
    public int LocalOrderId { get; set; }
    public string RazorpayOrderId { get; set; } = string.Empty;
    public string RazorpayKeyId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "INR";
}