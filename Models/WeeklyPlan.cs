namespace Nefsem.API.Models;

public class WeeklyPlan
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int FoodId { get; set; }
    public string DayOfWeek { get; set; } = string.Empty; // Monday, Tuesday ...
    public string MealType { get; set; } = string.Empty;
    public DateTime WeekStartDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
    public Food? Food { get; set; }
}
