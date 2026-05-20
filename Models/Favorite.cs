namespace Nefsem.API.Models;

public class Favorite
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int FoodId { get; set; }
    public string ListName { get; set; } = "Favorilerim";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
    public Food? Food { get; set; }
}
