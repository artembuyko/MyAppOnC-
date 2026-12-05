using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using MyApp.Models;

namespace MyApp.Pages.Admin;

[Authorize(Roles = "ADMIN")]
public class UsersModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public UsersModel(ApplicationDbContext db) => _db = db;

    public List<User> Users { get; set; } = new();

    [BindProperty] public string NewLogin { get; set; } = string.Empty;
    [BindProperty] public string NewPassword { get; set; } = string.Empty;
    [BindProperty] public string NewRole { get; set; } = "USER";

    public async Task OnGetAsync()
    {
        Users = await _db.Users.Include(u => u.Feeders).OrderBy(u => u.Id).ToListAsync();
    }

    public async Task<IActionResult> OnPostAddUserAsync()
    {
        if (string.IsNullOrWhiteSpace(NewLogin) || string.IsNullOrWhiteSpace(NewPassword))
        {
            TempData["Error"] = "Логин и пароль не могут быть пустыми.";
            return RedirectToPage();
        }

        if (await _db.Users.AnyAsync(u => u.Login == NewLogin))
        {
            TempData["Error"] = "Пользователь с таким логином уже существует.";
            return RedirectToPage();
        }

        var hasher = new PasswordHasher<User>();
        var user = new User { Login = NewLogin, Role = NewRole };
        user.PasswordHash = hasher.HashPassword(user, NewPassword);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Пользователь {NewLogin} успешно создан.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteUserAsync(int id)
    {
        var user = await _db.Users.Include(u => u.Feeders).FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return RedirectToPage();

        if (user.Feeders.Any())
        {
            TempData["Error"] = "Нельзя удалить пользователя, пока у него есть кормушки!";
            return RedirectToPage();
        }

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Пользователь удален.";
        return RedirectToPage();
    }
}