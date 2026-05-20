using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nefsem.API.Data;
using Nefsem.API.Models;

namespace Nefsem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WaterController : ControllerBase
{
    private readonly AppDbContext _db;
    public WaterController(AppDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> GetByDate([FromQuery] string? date)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var targetDate = string.IsNullOrWhiteSpace(date)
            ? DateTime.UtcNow.Date
            : DateTime.Parse(date).Date;

        var logs = await _db.WaterLogs
            .Where(w => w.UserId == userId && w.LogDate == targetDate)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync();

        var totalMl = logs.Sum(w => w.AmountMl);

        var profile = await _db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        var goalMl = profile != null ? (int)(profile.Weight * 35) : 2500;

        return Ok(new { logs, totalMl, goalMl, date = targetDate.ToString("yyyy-MM-dd") });
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] WaterDto dto)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var log = new WaterLog
        {
            UserId = userId.Value,
            AmountMl = dto.AmountMl > 0 ? dto.AmountMl : 250,
            LogDate = DateTime.UtcNow.Date
        };

        _db.WaterLogs.Add(log);
        await _db.SaveChangesAsync();
        return Ok(log);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var log = await _db.WaterLogs.FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);
        if (log == null) return NotFound(new { message = "Record not found." });

        _db.WaterLogs.Remove(log);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Water log deleted." });
    }

    [HttpDelete("reset")]
    public async Task<IActionResult> ResetDay([FromQuery] string? date)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var targetDate = string.IsNullOrWhiteSpace(date)
            ? DateTime.UtcNow.Date
            : DateTime.Parse(date).Date;

        var logs = await _db.WaterLogs
            .Where(w => w.UserId == userId && w.LogDate == targetDate)
            .ToListAsync();

        _db.WaterLogs.RemoveRange(logs);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Daily water log reset." });
    }
}

public record WaterDto(int AmountMl);
