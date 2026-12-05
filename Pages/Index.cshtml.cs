using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using MyApp.Models;
using System.Security.Claims;

namespace MyApp.Pages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public IndexModel(ApplicationDbContext db)
    {
        _db = db;
    }

    // Свойства для передачи данных в HTML
    public List<Feeder> Feeders { get; set; } = new();
    
    public int TotalFeeders { get; set; }
    public int WorkingFeeders { get; set; }
    public int LowFoodFeeders { get; set; }

    public async Task OnGetAsync()
    {
        // 1. Узнаем ID текущего авторизованного пользователя
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdString, out int userId)) return; // Если не вошел - ничего не грузим

        // 2. Достаем кормушки ТОЛЬКО этого пользователя
        Feeders = await _db.Feeders
            .Where(f => f.UserId == userId)
            .OrderBy(f => f.Name)
            .ToListAsync();

        // 3. Считаем статистику для карточек
        TotalFeeders = Feeders.Count;
        WorkingFeeders = Feeders.Count(f => f.Status == "Working");
        LowFoodFeeders = Feeders.Count(f => f.Status == "LowFood" || f.Status == "Empty");
    }
}