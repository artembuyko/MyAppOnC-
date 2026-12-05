using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyApp.Data;
using MyApp.Data;

namespace MyApp.Pages.Items;

public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public DeleteModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public Item Item { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await _db.Items.FindAsync(id);
        if (item is null) return NotFound();
        Item = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var item = await _db.Items.FindAsync(Item.Id);
        if (item is not null)
        {
            _db.Items.Remove(item);
            await _db.SaveChangesAsync();
        }
        return RedirectToPage("Index");
    }
}