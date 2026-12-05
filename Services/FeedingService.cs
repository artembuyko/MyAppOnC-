using MyApp.Data;
using MyApp.Models;

namespace MyApp.Services;

public class FeedingService
{
    private readonly ApplicationDbContext _db;

    public FeedingService(ApplicationDbContext db)
    {
        _db = db;
    }

    // Метод ручного кормления
    public async Task<(bool Success, string Message)> FeedManuallyAsync(int feederId, double amount)
    {
        var feeder = await _db.Feeders.FindAsync(feederId);
        if (feeder == null) return (false, "Кормушка не найдена");

        // 1. Проверки
        if (amount <= 0) return (false, "Количество корма должно быть больше нуля");
        if (feeder.CurrentFoodAmount < amount) return (false, $"Недостаточно корма в баке. Доступно: {feeder.CurrentFoodAmount} г.");

        // 2. Логика для разных типов (имитация)
        if (feeder.Type == "Dispenser")
        {
            // Дозатор выдает порциями. Допустим, кратность 10г.
            if (amount % 10 != 0) return (false, "Для дозатора порция должна быть кратна 10 г.");
        }
        else if (feeder.Type == "Auger")
        {
            // Винтовая подача: 10 г/сек. (Мы просто имитируем, что это заняло время)
            // В реальном приложении здесь была бы задержка, но для веба делаем мгновенно.
        }

        // 3. Выполняем кормление
        feeder.CurrentFoodAmount -= amount;
        
        // Обновляем статус
        if (feeder.CurrentFoodAmount <= 0) feeder.Status = "Empty";
        else if (feeder.CurrentFoodAmount < feeder.Capacity * 0.2) feeder.Status = "LowFood";
        else feeder.Status = "Working";

        // 4. Записываем историю
        var history = new FeedingHistory
        {
            FeederId = feeder.Id,
            FoodAmount = amount,
            FeedingType = "Manual",
            CreatedAt = DateTime.UtcNow,
            IsSuccessful = true
        };
        _db.FeedingHistories.Add(history);

        // 5. Записываем в журнал событий
        var log = new EventLog
        {
            FeederId = feeder.Id,
            EventType = "Feeding",
            Description = $"Ручное кормление: выдано {amount} г.",
            CreatedAt = DateTime.UtcNow
        };
        _db.EventLogs.Add(log);

        await _db.SaveChangesAsync();
        return (true, $"Успешно выдано {amount} г корма.");
    }

    // Метод наполнения бака
    public async Task<(bool Success, string Message)> RefillAsync(int feederId, double amount)
    {
        var feeder = await _db.Feeders.FindAsync(feederId);
        if (feeder == null) return (false, "Кормушка не найдена");

        if (amount <= 0) return (false, "Количество корма должно быть больше нуля");
        
        if (feeder.CurrentFoodAmount + amount > feeder.Capacity)
        {
            return (false, $"Переполнение! Максимальная вместимость: {feeder.Capacity} г. Сейчас в баке: {feeder.CurrentFoodAmount} г.");
        }

        feeder.CurrentFoodAmount += amount;
        
        if (feeder.CurrentFoodAmount >= feeder.Capacity * 0.2) feeder.Status = "Working";

        var log = new EventLog
        {
            FeederId = feeder.Id,
            EventType = "Refill",
            Description = $"Бак наполнен на {amount} г.",
            CreatedAt = DateTime.UtcNow
        };
        _db.EventLogs.Add(log);

        await _db.SaveChangesAsync();
        return (true, $"Бак успешно наполнен на {amount} г.");
    }
}