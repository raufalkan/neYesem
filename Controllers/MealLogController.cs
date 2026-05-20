using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nefsem.API.Data;
using Nefsem.API.Models;

namespace Nefsem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MealLogController : ControllerBase
{
    private readonly AppDbContext _db;
    public MealLogController(AppDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> GetByDate([FromQuery] string? date)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var targetDate = string.IsNullOrWhiteSpace(date)
            ? DateTime.UtcNow.Date
            : DateTime.Parse(date).Date;

        var logs = await _db.MealLogs
            .Include(m => m.Food)
            .Where(m => m.UserId == userId && m.LogDate.Date == targetDate)
            .OrderBy(m => m.MealType)
            .ToListAsync();

        var totalCalories = logs.Sum(m => m.CaloriesConsumed);

        return Ok(new { logs, totalCalories, date = targetDate.ToString("yyyy-MM-dd") });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MealLogDto dto)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var food = await _db.Foods.FindAsync(dto.FoodId);
        if (food == null) return NotFound(new { message = "Food not found." });

        var log = new MealLog
        {
            UserId = userId.Value,
            FoodId = dto.FoodId,
            MealType = dto.MealType,
            Portion = dto.Portion,
            CaloriesConsumed = (int)(food.Calories * dto.Portion),
            LogDate = DateTime.UtcNow.Date
        };

        _db.MealLogs.Add(log);
        await _db.SaveChangesAsync();

        await _db.Entry(log).Reference(l => l.Food).LoadAsync();
        return Ok(log);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] MealLogUpdateDto dto)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var log = await _db.MealLogs.Include(m => m.Food).FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);
        if (log == null) return NotFound(new { message = "Record not found." });

        log.Portion = dto.Portion;
        log.MealType = dto.MealType;
        log.CaloriesConsumed = (int)(log.Food!.Calories * dto.Portion);

        await _db.SaveChangesAsync();
        return Ok(log);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var log = await _db.MealLogs.FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);
        if (log == null) return NotFound(new { message = "Record not found." });

        _db.MealLogs.Remove(log);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Record deleted." });
    }
}

public record MealLogDto(int FoodId, string MealType, double Portion);
public record MealLogUpdateDto(string MealType, double Portion);
