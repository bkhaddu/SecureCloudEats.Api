using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureCloudEats.Api.Data;
using SecureCloudEats.Api.DTOs;
using SecureCloudEats.Api.Models;
using SecureCloudEats.Api.Services.Interfaces;

namespace SecureCloudEats.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IRazorpayService _razorpayService;
    private readonly IConfiguration _configuration;

    public OrdersController(
        AppDbContext context,
        IRazorpayService razorpayService,
        IConfiguration configuration)
    {
        _context = context;
        _razorpayService = razorpayService;
        _configuration = configuration;
    }

    [HttpPost("create")]
    public async Task<ActionResult<CreateRazorpayOrderResponse>> CreateOrder(CreateOrderRequest request)
    {
        var userId = GetUserId();

        var restaurantExists = await _context.Restaurants
            .AnyAsync(x => x.Id == request.RestaurantId && x.IsActive);

        if (!restaurantExists)
        {
            return BadRequest("Invalid restaurant.");
        }

        var foodItemIds = request.Items.Select(x => x.FoodItemId).ToList();

        var foodItems = await _context.FoodItems
            .Where(x => foodItemIds.Contains(x.Id) && x.RestaurantId == request.RestaurantId && x.IsAvailable)
            .ToListAsync();

        if (foodItems.Count != foodItemIds.Count)
        {
            return BadRequest("Some food items are invalid.");
        }

        decimal totalAmount = 0;

        var order = new Order
        {
            UserId = userId,
            RestaurantId = request.RestaurantId,
            Status = "Created",

            DeliveryAddress = request.DeliveryAddress.Trim(),
            DeliveryCity = request.DeliveryCity.Trim(),
            DeliveryState = request.DeliveryState.Trim(),
            DeliveryPostalCode = request.DeliveryPostalCode.Trim(),
            DeliveryCountry = request.DeliveryCountry.Trim(),
            DeliveryLatitude = request.DeliveryLatitude,
            DeliveryLongitude = request.DeliveryLongitude
        };

        foreach (var itemRequest in request.Items)
        {
            var food = foodItems.First(x => x.Id == itemRequest.FoodItemId);

            totalAmount += food.Price * itemRequest.Quantity;

            order.Items.Add(new OrderItem
            {
                FoodItemId = food.Id,
                Quantity = itemRequest.Quantity,
                UnitPrice = food.Price
            });
        }

        order.TotalAmount = totalAmount;

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        var receipt = $"order_rcptid_{order.Id}";
        var razorpayOrderId = await _razorpayService.CreateOrderAsync(totalAmount, receipt);

        order.RazorpayOrderId = razorpayOrderId;

        _context.PaymentLogs.Add(new PaymentLog
        {
            OrderId = order.Id,
            RazorpayOrderId = razorpayOrderId,
            Status = "Created"
        });

        await _context.SaveChangesAsync();

        return Ok(new CreateRazorpayOrderResponse
        {
            LocalOrderId = order.Id,
            RazorpayOrderId = razorpayOrderId,
            RazorpayKeyId = _configuration["Razorpay:KeyId"] ?? string.Empty,
            Amount = totalAmount,
            Currency = "INR"
        });
    }

    [HttpPost("verify-payment")]
    public async Task<IActionResult> VerifyPayment(VerifyPaymentRequest request)
    {
        var userId = GetUserId();

        var order = await _context.Orders
            .FirstOrDefaultAsync(x => x.Id == request.LocalOrderId && x.UserId == userId);

        if (order == null)
        {
            return NotFound("Order not found.");
        }

        if (order.RazorpayOrderId != request.RazorpayOrderId)
        {
            return BadRequest("Order mismatch.");
        }

        if (order.IsPaid)
        {
            return Ok(new { message = "Payment already verified.", orderId = order.Id, status = order.Status });
        }

        var duplicatePayment = await _context.Orders
            .AnyAsync(x => x.RazorpayPaymentId == request.RazorpayPaymentId && x.Id != order.Id);

        if (duplicatePayment)
        {
            return BadRequest("Payment id already linked to another order.");
        }

        var isValid = _razorpayService.VerifyPaymentSignature(
            request.RazorpayOrderId,
            request.RazorpayPaymentId,
            request.RazorpaySignature
        );

        if (!isValid)
        {
            return BadRequest("Payment signature verification failed.");
        }

        order.IsPaid = true;
        order.Status = NextStatus(order.Status, "Paid");
        order.RazorpayPaymentId = request.RazorpayPaymentId;

        var restaurant = await _context.Restaurants
            .FirstOrDefaultAsync(x => x.Id == order.RestaurantId);

        if (restaurant != null)
        {
            var trackingExists = await _context.DeliveryTrackings
                .AnyAsync(x => x.OrderId == order.Id);

            if (!trackingExists)
            {
                _context.DeliveryTrackings.Add(new DeliveryTracking
                {
                    OrderId = order.Id,
                    PickupLatitude = restaurant.Latitude,
                    PickupLongitude = restaurant.Longitude,
                    DropLatitude = order.DeliveryLatitude,
                    DropLongitude = order.DeliveryLongitude,
                    CurrentLatitude = restaurant.Latitude,
                    CurrentLongitude = restaurant.Longitude,
                    Status = "Order Placed"
                });
            }
        }

        var paymentLog = await _context.PaymentLogs
            .FirstOrDefaultAsync(x => x.OrderId == order.Id);

        if (paymentLog != null)
        {
            paymentLog.RazorpayPaymentId = request.RazorpayPaymentId;
            paymentLog.Status = "Paid";
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Payment verified successfully.",
            orderId = order.Id,
            status = order.Status
        });
    }

    [AllowAnonymous]
    [HttpPost("razorpay-webhook")]
    public async Task<IActionResult> RazorpayWebhook()
    {
        var webhookSecret = _configuration["Razorpay:WebhookSecret"];
        if (string.IsNullOrWhiteSpace(webhookSecret))
        {
            return Unauthorized("Webhook secret not configured.");
        }

        Request.EnableBuffering();
        using var reader = new StreamReader(Request.Body, Encoding.UTF8, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        Request.Body.Position = 0;

        var signature = Request.Headers["X-Razorpay-Signature"].ToString();
        if (string.IsNullOrWhiteSpace(signature) || !VerifyWebhookSignature(body, signature, webhookSecret))
        {
            return Unauthorized("Invalid webhook signature.");
        }

        using var json = JsonDocument.Parse(body);
        var root = json.RootElement;

        if (!root.TryGetProperty("event", out var eventElement) || eventElement.GetString() != "payment.captured")
        {
            return Ok(new { message = "Ignored webhook event." });
        }

        var paymentEntity = root.GetProperty("payload").GetProperty("payment").GetProperty("entity");
        var razorpayOrderId = paymentEntity.GetProperty("order_id").GetString();
        var razorpayPaymentId = paymentEntity.GetProperty("id").GetString();

        if (string.IsNullOrWhiteSpace(razorpayOrderId) || string.IsNullOrWhiteSpace(razorpayPaymentId))
        {
            return BadRequest("Invalid webhook payload.");
        }

        var order = await _context.Orders.FirstOrDefaultAsync(x => x.RazorpayOrderId == razorpayOrderId);
        if (order == null)
        {
            return NotFound("Order not found for webhook.");
        }

        if (!order.IsPaid)
        {
            order.IsPaid = true;
            order.RazorpayPaymentId = razorpayPaymentId;
            order.Status = NextStatus(order.Status, "Paid");
        }

        var paymentLog = await _context.PaymentLogs.FirstOrDefaultAsync(x => x.OrderId == order.Id);
        if (paymentLog != null)
        {
            paymentLog.RazorpayPaymentId = razorpayPaymentId;
            paymentLog.Status = "Paid";
        }

        await _context.SaveChangesAsync();

        return Ok(new { message = "Webhook processed." });
    }

    [HttpGet("my-orders")]
    public async Task<IActionResult> MyOrders()
    {
        var userId = GetUserId();

        var orders = await _context.Orders
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new
            {
                x.Id,
                x.TotalAmount,
                x.Status,
                x.IsPaid,
                x.CreatedAtUtc,
                x.RazorpayOrderId,
                x.DeliveryAddress,
                x.DeliveryCity,
                x.DeliveryState,
                x.DeliveryPostalCode,
                x.DeliveryCountry,
                x.DeliveryLatitude,
                x.DeliveryLongitude,
                Items = x.Items.Select(i => new
                {
                    i.FoodItemId,
                    FoodName = i.FoodItem!.Name,
                    i.Quantity,
                    i.UnitPrice
                })
            })
            .ToListAsync();

        return Ok(orders);
    }

    private int GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new UnauthorizedAccessException("User id missing.");
        }

        return int.Parse(value);
    }

    private static string NextStatus(string current, string target)
    {
        var flow = new Dictionary<string, string[]>
        {
            ["Created"] = ["Paid", "Cancelled"],
            ["Paid"] = ["Preparing", "Cancelled"],
            ["Preparing"] = ["Out for Delivery", "Cancelled"],
            ["Out for Delivery"] = ["Delivered"],
            ["Delivered"] = [],
            ["Cancelled"] = []
        };

        if (!flow.TryGetValue(current, out var allowed) || !allowed.Contains(target))
        {
            throw new InvalidOperationException($"Invalid status transition from '{current}' to '{target}'.");
        }

        return target;
    }

    private static bool VerifyWebhookSignature(string body, string signature, string secret)
    {
        var keyBytes = Encoding.UTF8.GetBytes(secret);
        using var hmac = new HMACSHA256(keyBytes);
        var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(body));
        var generated = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
        return generated == signature.ToLowerInvariant();
    }
}
