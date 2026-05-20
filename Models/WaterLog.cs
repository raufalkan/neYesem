namespace Nefsem.API.Models;

public class WaterLog
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int AmountMl { get; set; }
    public DateTime LogDate { get; set; } = DateTime.UtcNow.Date;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
}
