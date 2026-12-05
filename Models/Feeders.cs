using System.ComponentModel.DataAnnotations;

namespace MyApp.Models;

public class Feeder
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Type { get; set; } = "Dispenser"; // "Dispenser" (дозатор) или "Auger" (винтовая)

    public int UserId { get; set; }
    public User? User { get; set; } // Ссылка на владельца

    public double Capacity { get; set; } // Максимальная вместимость (граммы)
    public double CurrentFoodAmount { get; set; } // Текущий корм (граммы)

    public string Status { get; set; } = "Working"; // "Working", "LowFood", "Empty", "Error" и т.д.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Связи
    public List<FeederTag> Tags { get; set; } = new();
    public List<FeederSchedule> FeederSchedules { get; set; } = new();
}