using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nefsem.API.Data;
using Nefsem.API.Models;
using System.Security.Cryptography;
using System.Text;

namespace Nefsem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    public AuthController(AppDbContext db) { _db = db; }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest(new { message = "All fields are required." });

        if (dto.Password.Length < 8)
            return BadRequest(new { message = "Password must be at least 8 characters." });

        if (!dto.Email.Contains("@"))
            return BadRequest(new { message = "Please enter a valid email." });

        var exists = await _db.Users.AnyAsync(u => u.Email == dto.Email);
        if (exists) return BadRequest(new { message = "This email is already registered." });

        var user = new User
        {
            Username = dto.Username.Trim(),
            Email = dto.Email.Trim().ToLower(),
            PasswordHash = HashPassword(dto.Password)
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("Username", user.Username);

        return Ok(new { message = "Registration successful.", userId = user.Id, username = user.Username });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest(new { message = "Email and password are required." });

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email.ToLower());
        if (user == null || user.PasswordHash != HashPassword(dto.Password))
            return Unauthorized(new { message = "Invalid email or password." });

        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("Username", user.Username);

        return Ok(new { message = "Login successful.", userId = user.Id, username = user.Username });
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return Ok(new { message = "Logged out." });
    }

    [HttpGet("check")]
    public IActionResult Check()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized(new { loggedIn = false });
        return Ok(new { loggedIn = true, userId, username = HttpContext.Session.GetString("Username") });
    }

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password + "nefsem_salt_2024"));
        return Convert.ToHexString(bytes);
    }
}

public record RegisterDto(string Username, string Email, string Password);
public record LoginDto(string Email, string Password);
