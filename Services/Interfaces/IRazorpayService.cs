namespace SecureCloudEats.Api.Services.Interfaces;

public interface IRazorpayService
{
    Task<string> CreateOrderAsync(decimal amountInRupees, string receipt);
    bool VerifyPaymentSignature(string orderId, string paymentId, string signature);
}