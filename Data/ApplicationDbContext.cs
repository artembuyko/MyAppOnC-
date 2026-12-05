using Microsoft.EntityFrameworkCore;
using MyApp.Models; // Подключаем наши модели

namespace MyApp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Таблицы в базе данных
    public DbSet<User> Users { get; set; }
    public DbSet<Feeder> Feeders { get; set; }
    public DbSet<FeederTag> FeederTags { get; set; }
    public DbSet<Schedule> Schedules { get; set; }
    public DbSet<ScheduleEntry> ScheduleEntries { get; set; }
    public DbSet<FeederSchedule> FeederSchedules { get; set; }
    public DbSet<EventLog> EventLogs { get; set; }
    public DbSet<FeedingHistory> FeedingHistories { get; set; }
    public DbSet<Notification> Notifications { get; set; }
}