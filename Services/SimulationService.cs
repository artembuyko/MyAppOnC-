using Microsoft.EntityFrameworkCore;
using MyApp.Data;

namespace MyApp.Services;

// BackgroundService - это встроенный класс ASP.NET для фоновых задач
public class SimulationService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly SimulationState _state;

    public SimulationService(IServiceScopeFactory scopeFactory, SimulationState state)
    {
        _scopeFactory = scopeFactory;
        _state = state;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            if (_state.IsRunning)
            {
                // 1. Продвигаем симулируемое время вперед
                _state.SimulatedTime = _state.SimulatedTime.AddSeconds(1 * _state.SpeedMultiplier);

                // 2. Проверяем расписания
                await CheckSchedulesAsync();
            }

            // Ждем 1 реальную секунду
            await Task.Delay(1000, stoppingToken);
        }
    }

    private async Task CheckSchedulesAsync()
    {
        // Если симулируемая минута не изменилась, нет смысла запрашивать базу данных каждую секунду
        if (_state.SimulatedTime.Minute == _state.LastProcessedMinute.Minute &&
            _state.SimulatedTime.Hour == _state.LastProcessedMinute.Hour) return;

        // Запоминаем, что мы уже проверили эту минуту
        _state.LastProcessedMinute = _state.SimulatedTime;

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var feedingService = scope.ServiceProvider.GetRequiredService<FeedingService>();

        int currentDayOfWeek = (int)_state.SimulatedTime.DayOfWeek;
        if (currentDayOfWeek == 0) currentDayOfWeek = 7;

        var activeSchedules = await db.FeederSchedules
            .Include(fs => fs.Schedule)
                .ThenInclude(s => s!.Entries)
            .Where(fs => fs.Schedule!.IsActive)
            .ToListAsync();

        foreach (var fs in activeSchedules)
        {
            foreach (var entry in fs.Schedule!.Entries)
            {
                if (entry.DaysOfWeek.Split(',').Contains(currentDayOfWeek.ToString()))
                {
                    var plannedTime = _state.SimulatedTime.Date.Add(entry.Time.ToTimeSpan());
                    var timeDiff = _state.SimulatedTime - plannedTime;
                    
                    if (timeDiff >= TimeSpan.Zero && timeDiff <= TimeSpan.FromHours(24))
                    {
                        var alreadyFed = await db.FeedingHistories.AnyAsync(h => 
                            h.FeederId == fs.FeederId && 
                            h.FeedingType == "Auto" &&
                            h.CreatedAt.Date == plannedTime.Date &&
                            h.CreatedAt >= plannedTime);

                        if (!alreadyFed)
                        {
                            await feedingService.FeedAutomaticallyAsync(fs.FeederId, entry.FoodAmount, _state.SimulatedTime);
                        }
                    }
                }
            }
        }
    }
}