namespace Nefsem.API.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public UserProfile? Profile { get; set; }
    public ICollection<MealLog> MealLogs { get; set; } = new List<MealLog>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<WeeklyPlan> WeeklyPlans { get; set; } = new List<WeeklyPlan>();
    public ICollection<WaterLog> WaterLogs { get; set; } = new List<WaterLog>();
}
