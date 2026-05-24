using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using SecureCloudEats.Api.Services.Interfaces;

namespace SecureCloudEats.Api.Services;

public class RazorpayService : IRazorpayService
{
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;

    public RazorpayService(IConfiguration configuration, HttpClient httpClient)
    {
        _configuration = configuration;
        _httpClient = httpClient;
    }

    public async Task<string> CreateOrderAsync(decimal amountInRupees, string receipt)
    {
        var keyId = _configuration["Razorpay:KeyId"];
        var keySecret = _configuration["Razorpay:KeySecret"];

        if (string.IsNullOrWhiteSpace(keyId) || string.IsNullOrWhiteSpace(keySecret))
        {
            throw new InvalidOperationException("Razorpay credentials are missing.");
        }

        var amountInPaise = Convert.ToInt32(amountInRupees * 100);

        var payload = new
        {
            amount = amountInPaise,
            currency = "INR",
            receipt = receipt,
            payment_capture = 1
        };

        var json = JsonSerializer.Serialize(payload);
        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.razorpay.com/v1/orders");
        request.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var authValue = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{keyId}:{keySecret}"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", authValue);

        var response = await _httpClient.SendAsync(request);
        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Razorpay order creation failed: {responseBody}");
        }

        using var document = JsonDocument.Parse(responseBody);
        var razorpayOrderId = document.RootElement.GetProperty("id").GetString();

        if (string.IsNullOrWhiteSpace(razorpayOrderId))
        {
            throw new InvalidOperationException("Razorpay order id not returned.");
        }

        return razorpayOrderId;
    }

    public bool VerifyPaymentSignature(string orderId, string paymentId, string signature)
    {
        var keySecret = _configuration["Razorpay:KeySecret"];

        if (string.IsNullOrWhiteSpace(keySecret))
        {
            throw new InvalidOperationException("Razorpay secret is missing.");
        }

        var payload = $"{orderId}|{paymentId}";
        var secretBytes = Encoding.UTF8.GetBytes(keySecret);

        using var hmac = new HMACSHA256(secretBytes);
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        var generatedSignature = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();

        return generatedSignature == signature;
    }
}