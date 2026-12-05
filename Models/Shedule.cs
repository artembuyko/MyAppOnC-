using System.ComponentModel.DataAnnotations;

namespace MyApp.Models;

public class Schedule
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public int UserId { get; set; }
    public User? User { get; set; }

    public bool IsActive { get; set; } = true;

    public List<ScheduleEntry> Entries { get; set; } = new();
    public List<FeederSchedule> FeederSchedules { get; set; } = new();
}