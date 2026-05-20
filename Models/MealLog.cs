namespace Nefsem.API.Models;

public class MealLog
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int FoodId { get; set; }
    public string MealType { get; set; } = string.Empty; // breakfast, lunch, dinner, snack
    public double Portion { get; set; } = 1.0;
    public int CaloriesConsumed { get; set; }
    public DateTime LogDate { get; set; } = DateTime.UtcNow.Date;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
    public Food? Food { get; set; }
}
