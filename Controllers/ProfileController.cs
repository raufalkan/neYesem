using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nefsem.API.Data;
using Nefsem.API.Models;

namespace Nefsem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfileController : ControllerBase
{
    private readonly AppDbContext _db;
    public ProfileController(AppDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var profile = await _db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        if (profile == null) return NotFound(new { message = "Profile not found." });
        return Ok(profile);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UserProfile dto)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var existing = await _db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        if (existing != null) return BadRequest(new { message = "Profile already exists. Use update instead." });

        dto.Id = 0;
        dto.UserId = userId.Value;
        dto.DailyCalorieGoal = CalculateCalories(dto);
        dto.UpdatedAt = DateTime.UtcNow;

        _db.UserProfiles.Add(dto);
        await _db.SaveChangesAsync();
        return Ok(dto);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UserProfile updated)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var profile = await _db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        if (profile == null) return NotFound(new { message = "Profile not found." });

        profile.Weight = updated.Weight;
        profile.Height = updated.Height;
        profile.Age = updated.Age;
        profile.Gender = updated.Gender;
        profile.ActivityLevel = updated.ActivityLevel;
        profile.Goal = updated.Goal;
        profile.DietPreference = updated.DietPreference;
        profile.DailyCalorieGoal = CalculateCalories(updated);
        profile.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(profile);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var profile = await _db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        if (profile == null) return NotFound(new { message = "Profile not found." });

        _db.UserProfiles.Remove(profile);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Profile deleted." });
    }

    private static int CalculateCalories(UserProfile p)
    {
        double bmr = p.Gender == "male"
            ? 10 * p.Weight + 6.25 * p.Height - 5 * p.Age + 5
            : 10 * p.Weight + 6.25 * p.Height - 5 * p.Age - 161;

        double multiplier = p.ActivityLevel switch
        {
            "sedentary" => 1.2,
            "light" => 1.375,
            "moderate" => 1.55,
            "active" => 1.725,
            "veryactive" => 1.9,
            _ => 1.55
        };

        double tdee = bmr * multiplier;

        return p.Goal switch
        {
            "lose" => (int)(tdee - 500),
            "gain" => (int)(tdee + 300),
            _ => (int)tdee
        };
    }
}
