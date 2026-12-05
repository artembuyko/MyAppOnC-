using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyApp.Data;

namespace MyApp.Pages.Items;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public EditModel(ApplicationDbContext db) => _db = db;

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
        if (!ModelState.IsValid) return Page();

        var itemInDb = await _db.Items.FindAsync(Item.Id);
        if (itemInDb is null) return NotFound();

        itemInDb.Name = Item.Name;
        await _db.SaveChangesAsync();

        return RedirectToPage("Index");
    }
}
