using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using MyApp.Models;
using System.Security.Claims;

namespace MyApp.Pages.Schedules;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public EditModel(ApplicationDbContext db) => _db = db;

    public Schedule Schedule { get; set; } = null!;
    public List<Feeder> UserFeeders { get; set; } = new();

    // Для формы добавления нового времени
    [BindProperty] public TimeOnly? NewTime { get; set; }
    [BindProperty] public double NewAmount { get; set; }
    [BindProperty] public List<int> SelectedDays { get; set; } = new();

    // Для привязки кормушки
    [BindProperty] public int SelectedFeederId { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        
        var schedule = await _db.Schedules
            .Include(s => s.Entries)
            .Include(s => s.FeederSchedules)
                .ThenInclude(fs => fs.Feeder)
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

        if (schedule == null) return NotFound();

        Schedule = schedule;
        UserFeeders = await _db.Feeders.Where(f => f.UserId == userId).ToListAsync();
        return Page();
    }

    // Обработчик: Включить/Выключить расписание
    public async Task<IActionResult> OnPostToggleActiveAsync(int id)
    {
        var schedule = await _db.Schedules.FindAsync(id);
        if (schedule != null)
        {
            schedule.IsActive = !schedule.IsActive;
            await _db.SaveChangesAsync();
        }
        return RedirectToPage(new { id });
    }

    // Обработчик: Добавить время кормления
    public async Task<IActionResult> OnPostAddEntryAsync(int id)
    {
        if (NewTime == null || NewAmount <= 0)
        {
            TempData["Error"] = "Укажите корректное время и количество корма больше нуля.";
            return RedirectToPage(new { id });
        }

        if (SelectedDays.Count == 0)
        {
            TempData["Error"] = "Выберите хотя бы один день недели.";
            return RedirectToPage(new { id });
        }

        var entry = new ScheduleEntry
        {
            ScheduleId = id,
            Time = NewTime.Value,
            FoodAmount = NewAmount,
            DaysOfWeek = string.Join(",", SelectedDays) // Сохраняем как "1,3,5"
        };

        _db.ScheduleEntries.Add(entry);
        await _db.SaveChangesAsync();
        return RedirectToPage(new { id });
    }

    // Обработчик: Удалить время
    public async Task<IActionResult> OnPostDeleteEntryAsync(int id, int entryId)
    {
        var entry = await _db.ScheduleEntries.FindAsync(entryId);
        if (entry != null && entry.ScheduleId == id)
        {
            _db.ScheduleEntries.Remove(entry);
            await _db.SaveChangesAsync();
        }
        return RedirectToPage(new { id });
    }

    // Обработчик: Привязать к кормушке
       // Обработчик: Привязать к кормушке
        // Обработчик: Привязать к кормушке
       // Обработчик: Привязать к кормушке
    public async Task<IActionResult> OnPostAssignFeederAsync(int id)
    {
        try
        {
            if (SelectedFeederId <= 0)
            {
                TempData["Error"] = "Пожалуйста, выберите кормушку из списка.";
                return RedirectToPage(new { id });
            }

            var exists = await _db.FeederSchedules.AnyAsync(fs => fs.ScheduleId == id && fs.FeederId == SelectedFeederId);
            if (exists)
            {
                TempData["Error"] = "Эта кормушка уже привязана к расписанию.";
                return RedirectToPage(new { id });
            }

            _db.FeederSchedules.Add(new FeederSchedule { ScheduleId = id, FeederId = SelectedFeederId });
            await _db.SaveChangesAsync();
            
            // Просто перенаправляем, без сообщения
            return RedirectToPage(new { id });
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Ошибка базы данных: " + ex.Message;
            return RedirectToPage(new { id });
        }
    }
    
    // Обработчик: Отвязать кормушку
    public async Task<IActionResult> OnPostRemoveFeederAsync(int id, int feederId)
    {
        var fs = await _db.FeederSchedules.FirstOrDefaultAsync(x => x.ScheduleId == id && x.FeederId == feederId);
        if (fs != null)
        {
            _db.FeederSchedules.Remove(fs);
            await _db.SaveChangesAsync();
        }
        return RedirectToPage(new { id });
    }
}