using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nefsem.API.Data;
using Nefsem.API.Models;

namespace Nefsem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeeklyPlanController : ControllerBase
{
    private readonly AppDbContext _db;
    public WeeklyPlanController(AppDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> GetWeek()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var weekStart = DateTime.UtcNow.Date.AddDays(-(int)DateTime.UtcNow.DayOfWeek + 1);

        var plans = await _db.WeeklyPlans
            .Include(w => w.Food)
            .Where(w => w.UserId == userId && w.WeekStartDate == weekStart)
            .ToListAsync();

        return Ok(new { plans, weekStart = weekStart.ToString("yyyy-MM-dd") });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] WeeklyPlanDto dto)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var food = await _db.Foods.FindAsync(dto.FoodId);
        if (food == null) return NotFound(new { message = "Food not found." });

        var weekStart = DateTime.UtcNow.Date.AddDays(-(int)DateTime.UtcNow.DayOfWeek + 1);

        var existing = await _db.WeeklyPlans.FirstOrDefaultAsync(w =>
            w.UserId == userId && w.DayOfWeek == dto.DayOfWeek &&
            w.MealType == dto.MealType && w.WeekStartDate == weekStart);

        if (existing != null)
        {
            existing.FoodId = dto.FoodId;
            await _db.SaveChangesAsync();
            await _db.Entry(existing).Reference(e => e.Food).LoadAsync();
            return Ok(existing);
        }

        var plan = new WeeklyPlan
        {
            UserId = userId.Value,
            FoodId = dto.FoodId,
            DayOfWeek = dto.DayOfWeek,
            MealType = dto.MealType,
            WeekStartDate = weekStart
        };

        _db.WeeklyPlans.Add(plan);
        await _db.SaveChangesAsync();
        await _db.Entry(plan).Reference(p => p.Food).LoadAsync();
        return Ok(plan);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] WeeklyPlanUpdateDto dto)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var plan = await _db.WeeklyPlans.FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);
        if (plan == null) return NotFound(new { message = "Plan not found." });

        plan.FoodId = dto.FoodId;
        await _db.SaveChangesAsync();
        await _db.Entry(plan).Reference(p => p.Food).LoadAsync();
        return Ok(plan);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var plan = await _db.WeeklyPlans.FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);
        if (plan == null) return NotFound(new { message = "Plan not found." });

        _db.WeeklyPlans.Remove(plan);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Plan deleted." });
    }
}

public record WeeklyPlanDto(int FoodId, string DayOfWeek, string MealType);
public record WeeklyPlanUpdateDto(int FoodId);
