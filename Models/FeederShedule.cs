namespace MyApp.Models;

public class FeederSchedule
{
    public int Id { get; set; }
    public int FeederId { get; set; }
    public Feeder? Feeder { get; set; }

    public int ScheduleId { get; set; }
    public Schedule? Schedule { get; set; }
}