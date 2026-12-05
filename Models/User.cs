using System.ComponentModel.DataAnnotations;

namespace MyApp.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Login { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Role { get; set; } = "USER"; // "USER" или "ADMIN"

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Связь: у одного пользователя может быть много кормушек
    public List<Feeder> Feeders { get; set; } = new();
}