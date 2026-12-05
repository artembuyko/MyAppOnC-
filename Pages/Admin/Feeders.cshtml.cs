using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using MyApp.Models;

namespace MyApp.Pages.Admin;

[Authorize(Roles = "ADMIN")]
public class FeedersModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public FeedersModel(ApplicationDbContext db) => _db = db;

    public List<Feeder> Feeders { get; set; } = new();
    public List<User> Users { get; set; } = new();

    [BindProperty] public string NewName { get; set; } = string.Empty;
    [BindProperty] public string NewType { get; set; } = "Dispenser";
    [BindProperty] public int NewOwnerId { get; set; }
    [BindProperty] public double NewCapacity { get; set; } = 1000;

    public async Task OnGetAsync()
    {
        Feeders = await _db.Feeders.Include(f => f.User).OrderBy(f => f.Id).ToListAsync();
        Users = await _db.Users.Where(u => u.Role == "USER").ToListAsync(); // Выдаем кормушки только юзерам
    }

    public async Task<IActionResult> OnPostAddFeederAsync()
    {
        if (NewOwnerId <= 0 || string.IsNullOrWhiteSpace(NewName))
        {
            TempData["Error"] = "Укажите название и выберите владельца.";
            return RedirectToPage();
        }

        var feeder = new Feeder
        {
            Name = NewName,
            Type = NewType,
            UserId = NewOwnerId,
            Capacity = NewCapacity,
            CurrentFoodAmount = 0, // Создаем пустую
            Status = "Empty",
            CreatedAt = DateTime.UtcNow
        };

        _db.Feeders.Add(feeder);
        await _db.SaveChangesAsync();
        
        TempData["Success"] = $"Кормушка '{NewName}' создана и назначена.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteFeederAsync(int id)
    {
        var feeder = await _db.Feeders.FindAsync(id);
        if (feeder != null)
        {
            _db.Feeders.Remove(feeder);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Кормушка удалена.";
        }
        return RedirectToPage();
    }
}