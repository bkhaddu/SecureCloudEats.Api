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

        var query = _context.Restaurants
            .AsNoTracking()
            .Where(x => x.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = $"%{search.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.Name, term) || EF.Functions.Like(x.Address, term));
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
                x.ImageUrl,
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
            ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude
        };

        _context.Restaurants.Add(restaurant);
        await _context.SaveChangesAsync();

        return Ok(restaurant);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateRestaurant(int id, UpdateRestaurantRequest request)
    {
        var restaurant = await _context.Restaurants.FirstOrDefaultAsync(x => x.Id == id);
        if (restaurant == null)
        {
            return NotFound("Restaurant not found.");
        }

        restaurant.Name = request.Name.Trim();
        restaurant.Address = request.Address.Trim();
        restaurant.ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim();
        restaurant.Latitude = request.Latitude;
        restaurant.Longitude = request.Longitude;
        if (request.IsActive.HasValue)
        {
            restaurant.IsActive = request.IsActive.Value;
        }

        await _context.SaveChangesAsync();
        return Ok(restaurant);
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> PatchRestaurant(int id, PatchRestaurantRequest request)
    {
        var restaurant = await _context.Restaurants.FirstOrDefaultAsync(x => x.Id == id);
        if (restaurant == null)
        {
            return NotFound("Restaurant not found.");
        }

        if (request.Name is not null)
        {
            restaurant.Name = request.Name.Trim();
        }

        if (request.Address is not null)
        {
            restaurant.Address = request.Address.Trim();
        }

        if (request.ImageUrl is not null)
        {
            restaurant.ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim();
        }

        if (request.Latitude.HasValue)
        {
            restaurant.Latitude = request.Latitude.Value;
        }

        if (request.Longitude.HasValue)
        {
            restaurant.Longitude = request.Longitude.Value;
        }

        if (request.IsActive.HasValue)
        {
            restaurant.IsActive = request.IsActive.Value;
        }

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
