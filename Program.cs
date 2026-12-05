using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Настраиваем куки-аутентификацию
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login"; // Если не авторизован, кидаем сюда
        options.LogoutPath = "/Logout";
        options.AccessDeniedPath = "/Login"; // Если нет прав (например, USER лезет в Admin)
    });

// Включаем проверку прав
builder.Services.AddAuthorization();

// Указываем, что ВСЕ страницы по умолчанию требуют входа, кроме самой страницы Login
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/"); // Защищаем всё
    options.Conventions.AllowAnonymousToPage("/Login"); // Открываем только логин
});

// Регистрируем состояние симуляции (Singleton - один на всё приложение)
builder.Services.AddSingleton<MyApp.Services.SimulationState>();

// Регистрируем фоновый сервис симуляции
builder.Services.AddHostedService<MyApp.Services.SimulationService>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));
builder.Services.AddScoped<MyApp.Services.FeedingService>();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    
    // 1. Применяем миграции (создаем таблицы, если их нет)
    db.Database.Migrate();
    
    // 2. Заполняем начальными данными (Админ и т.д.)
    DbSeeder.Seed(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // ДОЛЖНО БЫТЬ СТРОГО ПЕРЕД UseAuthorization!
app.UseAuthorization();

app.MapRazorPages();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.Run();