namespace MyApp.Services;

public class SimulationState
{
    // Текущее "сетевое" время симуляции
    public DateTime SimulatedTime { get; set; } = DateTime.UtcNow;
    
    // Скорость (1 = реальное время, 60 = 1 минута за 1 секунду)
    public double SpeedMultiplier { get; set; } = 1.0; 
    
    // Включена ли симуляция
    public bool IsRunning { get; set; } = true;

    // Чтобы не кормить дважды в одну и ту же минуту
    public DateTime LastProcessedMinute { get; set; } = DateTime.UtcNow;
}