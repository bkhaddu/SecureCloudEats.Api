using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureCloudEats.Api.Data;
using SecureCloudEats.Api.DTOs;
using SecureCloudEats.Api.Models;

namespace SecureCloudEats.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RestaurantsController : ControllerBase
{
    private readonly AppDbContext _context;

    public RestaurantsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetRestaurants([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _context.Restaurants.Where(x => x.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(x => x.Name.ToLower().Contains(term) || x.Address.ToLower().Contains(term));
        }

        var total = await query.CountAsync();
        var restaurants = await query
            .OrderBy(x => x.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new
            {
                x.Id,
                x.Name,
                x.Address,
                x.Latitude,
                x.Longitude
            })
            .ToListAsync();

        return Ok(new { total, page, pageSize, items = restaurants });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateRestaurant(CreateRestaurantRequest request)
    {
        var restaurant = new Restaurant
        {
            Name = request.Name.Trim(),
            Address = request.Address.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude
        };

        _context.Restaurants.Add(restaurant);
        await _context.SaveChangesAsync();

        return Ok(restaurant);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateRestaurant(int id, CreateRestaurantRequest request)
    {
        var restaurant = await _context.Restaurants.FirstOrDefaultAsync(x => x.Id == id);
        if (restaurant == null)
        {
            return NotFound("Restaurant not found.");
        }

        restaurant.Name = request.Name.Trim();
        restaurant.Address = request.Address.Trim();
        restaurant.Latitude = request.Latitude;
        restaurant.Longitude = request.Longitude;

        await _context.SaveChangesAsync();
        return Ok(restaurant);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeactivateRestaurant(int id)
    {
        var restaurant = await _context.Restaurants.FirstOrDefaultAsync(x => x.Id == id);
        if (restaurant == null)
        {
            return NotFound("Restaurant not found.");
        }

        restaurant.IsActive = false;
        await _context.SaveChangesAsync();
        return Ok(new { message = "Restaurant deactivated." });
    }
}
