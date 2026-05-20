namespace Nefsem.API.Models;

public class UserProfile
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public double Weight { get; set; }
    public double Height { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; } = "male";
    public string ActivityLevel { get; set; } = "moderate"; // sedentary, light, moderate, active, veryactive
    public string Goal { get; set; } = "maintain"; // lose, maintain, gain
    public string DietPreference { get; set; } = "normal"; // normal, vegetarian, vegan
    public int DailyCalorieGoal { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
}
