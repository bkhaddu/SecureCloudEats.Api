using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureCloudEats.Api.Data;
using SecureCloudEats.Api.DTOs;
using SecureCloudEats.Api.Models;

namespace SecureCloudEats.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FoodItemsController : ControllerBase
{
    private readonly AppDbContext _context;

    public FoodItemsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("featured")]
    public async Task<IActionResult> GetFeatured([FromQuery] int limit = 12)
    {
        limit = Math.Clamp(limit, 1, 50);

        var items = await _context.FoodItems
            .AsNoTracking()
            .Where(x => x.IsAvailable && x.Restaurant != null && x.Restaurant.IsActive)
            .OrderBy(x => x.Id)
            .Take(limit)
            .Select(x => new
            {
                x.Id,
                x.RestaurantId,
                restaurantName = x.Restaurant!.Name,
                x.Name,
                x.Category,
                x.Price,
                x.ImageUrl
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("restaurant/{restaurantId:int}")]
    public async Task<IActionResult> GetByRestaurant(int restaurantId, [FromQuery] string? search = null, [FromQuery] string? category = null)
    {
        var query = _context.FoodItems
            .AsNoTracking()
            .Where(x => x.RestaurantId == restaurantId && x.IsAvailable);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = $"%{search.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.Name, term));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var cat = category.Trim();
            query = query.Where(x => x.Category == cat);
        }

        var items = await query
            .OrderBy(x => x.Name)
            .Select(x => new
            {
                x.Id,
                x.RestaurantId,
                x.Name,
                x.Category,
                x.Price,
                x.ImageUrl
            })
            .ToListAsync();

        return Ok(items);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateFoodItem([FromBody] CreateFoodItemRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var restaurantExists = await _context.Restaurants
            .AnyAsync(x => x.Id == request.RestaurantId && x.IsActive);

        if (!restaurantExists)
        {
            return BadRequest("Restaurant does not exist.");
        }

        var foodItem = new FoodItem
        {
            RestaurantId = request.RestaurantId,
            Name = request.Name.Trim(),
            Category = request.Category.Trim(),
            Price = request.Price,
            ImageUrl = request.ImageUrl,
            IsAvailable = true
        };

        _context.FoodItems.Add(foodItem);
        await _context.SaveChangesAsync();

        return Ok(foodItem);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateFoodItem(int id, [FromBody] CreateFoodItemRequest request)
    {
        var foodItem = await _context.FoodItems.FirstOrDefaultAsync(x => x.Id == id);
        if (foodItem == null)
        {
            return NotFound("Food item not found.");
        }

        foodItem.RestaurantId = request.RestaurantId;
        foodItem.Name = request.Name.Trim();
        foodItem.Category = request.Category.Trim();
        foodItem.Price = request.Price;
        foodItem.ImageUrl = request.ImageUrl;

        await _context.SaveChangesAsync();
        return Ok(foodItem);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeactivateFoodItem(int id)
    {
        var foodItem = await _context.FoodItems.FirstOrDefaultAsync(x => x.Id == id);
        if (foodItem == null)
        {
            return NotFound("Food item not found.");
        }

        foodItem.IsAvailable = false;
        await _context.SaveChangesAsync();
        return Ok(new { message = "Food item deactivated." });
    }
}
