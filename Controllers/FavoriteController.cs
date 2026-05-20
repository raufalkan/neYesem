using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nefsem.API.Data;
using Nefsem.API.Models;

namespace Nefsem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FavoriteController : ControllerBase
{
    private readonly AppDbContext _db;
    public FavoriteController(AppDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var favs = await _db.Favorites
            .Include(f => f.Food)
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();

        return Ok(favs);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] FavoriteDto dto)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var exists = await _db.Favorites.AnyAsync(f => f.UserId == userId && f.FoodId == dto.FoodId);
        if (exists) return BadRequest(new { message = "Already in favorites." });

        var food = await _db.Foods.FindAsync(dto.FoodId);
        if (food == null) return NotFound(new { message = "Food not found." });

        var fav = new Favorite
        {
            UserId = userId.Value,
            FoodId = dto.FoodId,
            ListName = dto.ListName ?? "Favorilerim"
        };

        _db.Favorites.Add(fav);
        await _db.SaveChangesAsync();
        await _db.Entry(fav).Reference(f => f.Food).LoadAsync();
        return Ok(fav);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] FavoriteUpdateDto dto)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var fav = await _db.Favorites.FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId);
        if (fav == null) return NotFound(new { message = "Favorite not found." });

        fav.ListName = dto.ListName;
        await _db.SaveChangesAsync();
        return Ok(fav);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { message = "You must be logged in." });

        var fav = await _db.Favorites.FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId);
        if (fav == null) return NotFound(new { message = "Favorite not found." });

        _db.Favorites.Remove(fav);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Removed from favorites." });
    }
}

public record FavoriteDto(int FoodId, string? ListName);
public record FavoriteUpdateDto(string ListName);
