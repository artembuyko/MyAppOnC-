using System.ComponentModel.DataAnnotations;

namespace MyApp.Models;

public class FeederTag
{
    public int Id { get; set; }
    public int FeederId { get; set; }
    public Feeder? Feeder { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
}