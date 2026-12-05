using System.ComponentModel.DataAnnotations;

namespace MyApp.Models;

public class ScheduleEntry
{
    public int Id { get; set; }
    public int ScheduleId { get; set; }
    public Schedule? Schedule { get; set; }

    public TimeOnly Time { get; set; } // Время кормления (например, 08:30)
    public double FoodAmount { get; set; } // Сколько грамм выдать

    // Дни недели, когда это работает (например, "1,2,3,4,5" - Пн-Пт)
    public string DaysOfWeek { get; set; } = "1,2,3,4,5,6,7"; 
}