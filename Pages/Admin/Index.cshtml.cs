using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyApp.Data;

namespace MyApp.Pages.Admin;

[Authorize(Roles = "ADMIN")] // Дополнительная страховка
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public IndexModel(ApplicationDbContext db) => _db = db;

    public int TotalUsers { get; set; }
    public int TotalFeeders { get; set; }
    public double TotalFoodDispensed { get; set; }
    public List<MyApp.Models.EventLog> RecentLogs { get; set; } = new();

    public async Task OnGetAsync()
    {
        TotalUsers = await _db.Users.CountAsync();
        TotalFeeders = await _db.Feeders.CountAsync();
        TotalFoodDispensed = await _db.FeedingHistories.Where(h => h.IsSuccessful).SumAsync(h => h.FoodAmount);
        
        RecentLogs = await _db.EventLogs
            .Include(e => e.Feeder)
            .OrderByDescending(e => e.CreatedAt)
            .Take(10)
            .ToListAsync();
    }
}