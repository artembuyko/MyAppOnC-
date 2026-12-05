using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyApp.Data;

namespace MyApp.Pages.Items;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public IndexModel(ApplicationDbContext db) => _db = db;

    public List<Item> Items { get; set; } = new();

    public async Task OnGetAsync()
    {
        Items = await _db.Items.OrderByDescending(i => i.CreatedAt).ToListAsync();
    }
}