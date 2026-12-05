using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using MyApp.Models;
using System.Security.Claims;
using System.Text;

namespace MyApp.Pages.Logs;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public IndexModel(ApplicationDbContext db) => _db = db;

    public List<EventLog> Logs { get; set; } = new();
    
    // Свойства для фильтров
    [BindProperty(SupportsGet = true)] public string? EventType { get; set; }
    [BindProperty(SupportsGet = true)] public int? FeederId { get; set; }
    [BindProperty(SupportsGet = true)] public string? SearchText { get; set; }

    public List<Feeder> UserFeeders { get; set; } = new();

    public async Task OnGetAsync()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        
        // Получаем список кормушек для выпадающего списка фильтра
        UserFeeders = await _db.Feeders.Where(f => f.UserId == userId).ToListAsync();

        // Базовый запрос: берем все логи и подтягиваем связанные данные
        var query = _db.EventLogs
            .Include(e => e.Feeder)
            .Include(e => e.User)
            .AsQueryable();

        // Если это обычный пользователь - показываем только логи ЕГО кормушек и ЕГО действия
        if (!User.IsInRole("ADMIN"))
        {
            query = query.Where(e => (e.Feeder != null && e.Feeder.UserId == userId) || e.UserId == userId);
        }

        // Применяем фильтры
        if (!string.IsNullOrEmpty(EventType))
            query = query.Where(e => e.EventType == EventType);

        if (FeederId.HasValue && FeederId > 0)
            query = query.Where(e => e.FeederId == FeederId);

        if (!string.IsNullOrEmpty(SearchText))
            query = query.Where(e => e.Description.Contains(SearchText));

        // Сортируем по времени (сначала новые)
        Logs = await query.OrderByDescending(e => e.CreatedAt).Take(200).ToListAsync();
    }

    // Обработчик для экспорта в CSV
    public async Task<IActionResult> OnGetExportCsvAsync()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var query = _db.EventLogs.Include(e => e.Feeder).AsQueryable();

        if (!User.IsInRole("ADMIN"))
            query = query.Where(e => (e.Feeder != null && e.Feeder.UserId == userId) || e.UserId == userId);

        var logs = await query.OrderByDescending(e => e.CreatedAt).Take(500).ToListAsync();

        // Формируем CSV
        var sb = new StringBuilder();
        sb.AppendLine("Дата;Кормушка;Тип;Описание"); // Заголовки

        foreach (var log in logs)
        {
            var feederName = log.Feeder?.Name ?? "Система";
            // Очищаем описание от переносов строк и точек с запятой, чтобы не сломать CSV
            var desc = log.Description.Replace(";", ",").Replace("\n", " ").Replace("\r", "");
            sb.AppendLine($"{log.CreatedAt:dd.MM.yyyy HH:mm};{feederName};{log.EventType};{desc}");
        }

        // Возвращаем файл. Encoding.UTF8 с BOM нужен, чтобы Excel правильно открыл кириллицу
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv", $"logs_{DateTime.Now:yyyyMMdd}.csv");
    }
}