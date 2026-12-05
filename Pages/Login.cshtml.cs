using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using MyApp.Data;
using MyApp.Models;

namespace MyApp.Pages;

public class LoginModel : PageModel
{
    private readonly ApplicationDbContext _db;

    // Конструктор, куда внедряется база данных
    public LoginModel(ApplicationDbContext db)
    {
        _db = db;
    }

    // Модель для привязки полей из формы
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public class InputModel
    {
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public void OnGet()
    {
        // Если пользователь уже вошел, его не нужно пускать на страницу логина
        if (User.Identity?.IsAuthenticated == true)
        {
            Response.Redirect(User.IsInRole("ADMIN") ? "/Admin" : "/");
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Input.Login) || string.IsNullOrWhiteSpace(Input.Password))
        {
            ErrorMessage = "Введите логин и пароль";
            return Page();
        }

        // Ищем пользователя в базе
        var user = _db.Users.FirstOrDefault(u => u.Login == Input.Login);
        
        if (user == null)
        {
            ErrorMessage = "Неверный логин или пароль";
            return Page();
        }

        // Проверяем пароль с помощью встроенного хешера
        var hasher = new PasswordHasher<User>();
        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, Input.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            ErrorMessage = "Неверный логин или пароль";
            return Page();
        }

        // Если всё ок — создаем "удостоверение" пользователя (Claims)
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Login),
            new Claim(ClaimTypes.Role, user.Role) // "USER" или "ADMIN"
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        // Входим в систему (создаем куки)
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity));

        // Перенаправляем в зависимости от роли
        if (user.Role == "ADMIN")
        {
            return RedirectToPage("/Admin/Index");
        }
        else
        {
            return RedirectToPage("/Index");
        }
    }
}