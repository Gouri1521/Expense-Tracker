using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models;

public class ApplicationUser
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(191)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(191)]
    public string NormalizedEmail { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, StringLength(10)]
    public string Role { get; set; } = AppRoles.User;

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    [ConcurrencyCheck]
    public int Version { get; set; } = 1;
}
