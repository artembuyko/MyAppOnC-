using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyApp.Data;
using MyApp.Models;
using System.Security.Claims;

namespace MyApp.Pages.Schedules;

public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public CreateModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public string ScheduleName { get; set; } = string.Empty;

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(ScheduleName))
        {
            ModelState.AddModelError("", "Введите название");
            return Page();
        }

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var schedule = new Schedule
        {
            Name = ScheduleName,
            UserId = userId,
            IsActive = true
        };

        _db.Schedules.Add(schedule);
        await _db.SaveChangesAsync();

        // Сразу перекидываем на страницу редактирования, чтобы добавить время и кормушки
        return RedirectToPage("./Edit", new { id = schedule.Id });
    }
}