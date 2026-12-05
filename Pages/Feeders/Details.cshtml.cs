using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using MyApp.Models;
using MyApp.Services;
using System.Security.Claims;

namespace MyApp.Pages.Feeders;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _db;
    private readonly FeedingService _feedingService;

    public DetailsModel(ApplicationDbContext db, FeedingService feedingService)
    {
        _db = db;
        _feedingService = feedingService;
    }

    public Feeder Feeder { get; set; } = null!;

    [BindProperty] public double FeedAmount { get; set; }
    [BindProperty] public double RefillAmount { get; set; }
    [BindProperty] public string NewTagName { get; set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        
        // Загружаем кормушку вместе с метками
        var feeder = await _db.Feeders
            .Include(f => f.Tags)
            .FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId);

        if (feeder == null) return NotFound(); // Защита от просмотра чужих кормушек

        Feeder = feeder;
        return Page();
    }

    // Обработчик ручного кормления
    public async Task<IActionResult> OnPostFeedAsync(int id)
    {
        if (User.IsInRole("ADMIN")) return Forbid(); // Админ не может кормить

        var result = await _feedingService.FeedManuallyAsync(id, FeedAmount);
        TempData["Message"] = result.Message;
        TempData["IsError"] = !result.Success;
        
        return RedirectToPage(new { id });
    }

    // Обработчик наполнения бака
    public async Task<IActionResult> OnPostRefillAsync(int id)
    {
        if (User.IsInRole("ADMIN")) return Forbid();

        var result = await _feedingService.RefillAsync(id, RefillAmount);
        TempData["Message"] = result.Message;
        TempData["IsError"] = !result.Success;
        
        return RedirectToPage(new { id });
    }

    // Обработчик добавления метки
    public async Task<IActionResult> OnPostAddTagAsync(int id)
    {
        if (!string.IsNullOrWhiteSpace(NewTagName))
        {
            var tag = new FeederTag { FeederId = id, Name = NewTagName };
            _db.FeederTags.Add(tag);
            await _db.SaveChangesAsync();
        }
        return RedirectToPage(new { id });
    }

    // Обработчик удаления метки
    public async Task<IActionResult> OnPostDeleteTagAsync(int id, int tagId)
    {
        var tag = await _db.FeederTags.FindAsync(tagId);
        if (tag != null && tag.FeederId == id)
        {
            _db.FeederTags.Remove(tag);
            await _db.SaveChangesAsync();
        }
        return RedirectToPage(new { id });
    }
}