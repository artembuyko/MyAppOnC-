using System.ComponentModel.DataAnnotations;

namespace MyApp.Models;

public class EventLog
{
    public int Id { get; set; }
    
    public int? UserId { get; set; } // Может быть null для системных событий
    public User? User { get; set; }

    public int? FeederId { get; set; } // Может быть null, если событие не связано с кормушкой
    public Feeder? Feeder { get; set; }

    [Required]
    [MaxLength(50)]
    public string EventType { get; set; } = string.Empty; // "Feeding", "Error", "Login" и т.д.

    [Required]
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}