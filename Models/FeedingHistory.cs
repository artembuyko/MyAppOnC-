namespace MyApp.Models;

public class FeedingHistory
{
    public int Id { get; set; }
    
    public int FeederId { get; set; }
    public Feeder? Feeder { get; set; }

    public double FoodAmount { get; set; }
    public string FeedingType { get; set; } = "Manual"; // "Manual" или "Auto"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsSuccessful { get; set; } = true;
}