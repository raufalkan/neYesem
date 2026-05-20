namespace Nefsem.API.Models;

public class Food
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Emoji { get; set; } = "🍽️";
    public int Calories { get; set; }
    public double Protein { get; set; }
    public double Carbs { get; set; }
    public double Fat { get; set; }
    public string MealType { get; set; } = "all"; // breakfast, lunch, dinner, snack, all
    public string Category { get; set; } = string.Empty; // sweet, savory, light, heavy
    public string DietType { get; set; } = "normal"; // normal, vegetarian, vegan
    public string ImageColor { get; set; } = "#FFF8F0";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
