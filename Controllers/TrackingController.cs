using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureCloudEats.Api.Data;
using SecureCloudEats.Api.DTOs;
using SecureCloudEats.Api.Models;

namespace SecureCloudEats.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TrackingController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TrackingController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{orderId:int}")]
        public async Task<IActionResult> GetTracking(int orderId)
        {
            var userId = GetUserId();
            var role = User.FindFirstValue(ClaimTypes.Role);

            var order = await _context.Orders
                .FirstOrDefaultAsync(x => x.Id == orderId);

            if (order == null)
            {
                return NotFound("Order not found.");
            }

            if (role != "Admin" && order.UserId != userId)
            {
                return Forbid();
            }

            var tracking = await _context.DeliveryTrackings
                .FirstOrDefaultAsync(x => x.OrderId == orderId);

            if (tracking == null)
            {
                return NotFound("Tracking not created yet.");
            }

            return Ok(new
            {
                tracking.OrderId,
                tracking.PickupLatitude,
                tracking.PickupLongitude,
                tracking.DropLatitude,
                tracking.DropLongitude,
                tracking.CurrentLatitude,
                tracking.CurrentLongitude,
                tracking.Status,
                tracking.UpdatedAtUtc
            });
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateTracking(CreateTrackingRequest request)
        {
            var userId = GetUserId();

            var order = await _context.Orders
                .FirstOrDefaultAsync(x => x.Id == request.OrderId && x.UserId == userId);

            if (order == null)
            {
                return NotFound("Order not found.");
            }

            var exists = await _context.DeliveryTrackings
                .AnyAsync(x => x.OrderId == request.OrderId);

            if (exists)
            {
                return BadRequest("Tracking already exists for this order.");
            }

            var restaurant = await _context.Restaurants
                .FirstOrDefaultAsync(x => x.Id == order.RestaurantId);

            if (restaurant == null)
            {
                return BadRequest("Restaurant not found for order.");
            }

            var tracking = new DeliveryTracking
            {
                OrderId = request.OrderId,

                PickupLatitude = restaurant.Latitude,
                PickupLongitude = restaurant.Longitude,

                DropLatitude = order.DeliveryLatitude,
                DropLongitude = order.DeliveryLongitude,

                CurrentLatitude = restaurant.Latitude,
                CurrentLongitude = restaurant.Longitude,

                Status = "Order Placed"
            };

            _context.DeliveryTrackings.Add(tracking);

            order.Status = "Order Placed";

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Tracking created.",
                tracking.OrderId,
                tracking.Status
            });
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateTracking(UpdateTrackingRequest request)
        {
            var role = User.FindFirstValue(ClaimTypes.Role);
            if (role != "Admin" && role != "Driver")
            {
                return Forbid();
            }

            var tracking = await _context.DeliveryTrackings
                .FirstOrDefaultAsync(x => x.OrderId == request.OrderId);

            if (tracking == null)
            {
                return NotFound("Tracking not found.");
            }

            tracking.CurrentLatitude = request.CurrentLatitude;
            tracking.CurrentLongitude = request.CurrentLongitude;
            tracking.Status = request.Status;
            tracking.UpdatedAtUtc = DateTime.UtcNow;

            var order = await _context.Orders
                .FirstOrDefaultAsync(x => x.Id == request.OrderId);

            if (order != null)
            {
                order.Status = request.Status;
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Tracking updated.",
                tracking.OrderId,
                tracking.Status
            });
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
    }
}
