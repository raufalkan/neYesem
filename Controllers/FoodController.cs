using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nefsem.API.Data;
using Nefsem.API.Models;

namespace Nefsem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FoodController : ControllerBase
{
    private readonly AppDbContext _db;
    public FoodController(AppDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? mealType, [FromQuery] string? search, [FromQuery] string? dietType)
    {
        var query = _db.Foods.Where(f => f.IsActive);

        if (!string.IsNullOrWhiteSpace(mealType) && mealType != "all")
            query = query.Where(f => f.MealType == mealType || f.MealType == "all");

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(f => f.Name.ToLower().Contains(search.ToLower()));

        if (!string.IsNullOrWhiteSpace(dietType) && dietType != "normal")
            query = query.Where(f => f.DietType == dietType);

        var foods = await query.OrderBy(f => f.Name).ToListAsync();
        return Ok(foods);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var food = await _db.Foods.FindAsync(id);
        if (food == null) return NotFound(new { message = "Food not found." });
        return Ok(food);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Food food)
    {
        if (HttpContext.Session.GetInt32("UserId") == null)
            return Unauthorized(new { message = "You must be logged in." });

        if (string.IsNullOrWhiteSpace(food.Name))
            return BadRequest(new { message = "Food name is required." });

        if (food.Calories < 0)
            return BadRequest(new { message = "Calories cannot be negative." });

        food.Id = 0;
        food.CreatedAt = DateTime.UtcNow;
        _db.Foods.Add(food);
        await _db.SaveChangesAsync();
        return Ok(food);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Food updated)
    {
        if (HttpContext.Session.GetInt32("UserId") == null)
            return Unauthorized(new { message = "You must be logged in." });

        var food = await _db.Foods.FindAsync(id);
        if (food == null) return NotFound(new { message = "Food not found." });

        food.Name = updated.Name;
        food.Emoji = updated.Emoji;
        food.Calories = updated.Calories;
        food.Protein = updated.Protein;
        food.Carbs = updated.Carbs;
        food.Fat = updated.Fat;
        food.MealType = updated.MealType;
        food.Category = updated.Category;
        food.DietType = updated.DietType;
        food.ImageColor = updated.ImageColor;

        await _db.SaveChangesAsync();
        return Ok(food);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (HttpContext.Session.GetInt32("UserId") == null)
            return Unauthorized(new { message = "You must be logged in." });

        var food = await _db.Foods.FindAsync(id);
        if (food == null) return NotFound(new { message = "Food not found." });

        food.IsActive = false;
        await _db.SaveChangesAsync();
        return Ok(new { message = "Food deleted." });
    }
}
