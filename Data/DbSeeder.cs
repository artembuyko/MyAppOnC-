using MyApp.Models;
using Microsoft.AspNetCore.Identity;

namespace MyApp.Data;

public static class DbSeeder
{
    public static void Seed(ApplicationDbContext db)
    {
        // Если пользователи уже есть, ничего не делаем (чтобы не дублировать данные)
        if (db.Users.Any()) return;

        var hasher = new PasswordHasher<User>();

        // 1. Создаем Администратора
        var admin = new User
        {
            Login = "admin",
            Role = "ADMIN",
            CreatedAt = DateTime.UtcNow
        };
        admin.PasswordHash = hasher.HashPassword(admin, "admin123");

        // 2. Создаем демонстрационного пользователя
        var user1 = new User
        {
            Login = "user1",
            Role = "USER",
            CreatedAt = DateTime.UtcNow
        };
        user1.PasswordHash = hasher.HashPassword(user1, "user123");

        db.Users.AddRange(admin, user1);
        db.SaveChanges();

        // 3. Создаем кормушки для user1
        var feeder1 = new Feeder
        {
            Name = "Кухня",
            Type = "Dispenser",
            UserId = user1.Id,
            Capacity = 1000,
            CurrentFoodAmount = 500,
            Status = "Working",
            CreatedAt = DateTime.UtcNow
        };

        var feeder2 = new Feeder
        {
            Name = "Балкон",
            Type = "Auger",
            UserId = user1.Id,
            Capacity = 2000,
            CurrentFoodAmount = 200,
            Status = "Working",
            CreatedAt = DateTime.UtcNow
        };

        db.Feeders.AddRange(feeder1, feeder2);
        db.SaveChanges();
        
        // Добавим пару меток
        db.FeederTags.Add(new FeederTag { FeederId = feeder1.Id, Name = "Барсик" });
        db.FeederTags.Add(new FeederTag { FeederId = feeder1.Id, Name = "Загородный дом" });
        db.SaveChanges();

                // 4. Демонстрационные расписания
        if (!db.Schedules.Any())
        {
            var schedule1 = new Schedule { Name = "Стандартное (Утро/Вечер)", UserId = user1.Id, IsActive = true };
            db.Schedules.Add(schedule1);
            db.SaveChanges();

            // Добавляем время: 08:00 и 20:00 по 50 г каждый день
            db.ScheduleEntries.Add(new ScheduleEntry { ScheduleId = schedule1.Id, Time = new TimeOnly(8, 0), FoodAmount = 50, DaysOfWeek = "1,2,3,4,5,6,7" });
            db.ScheduleEntries.Add(new ScheduleEntry { ScheduleId = schedule1.Id, Time = new TimeOnly(20, 0), FoodAmount = 50, DaysOfWeek = "1,2,3,4,5,6,7" });

            // Привязываем к кормушке "Кухня"
            db.FeederSchedules.Add(new FeederSchedule { ScheduleId = schedule1.Id, FeederId = feeder1.Id });

            db.SaveChanges();
        }
    }
}