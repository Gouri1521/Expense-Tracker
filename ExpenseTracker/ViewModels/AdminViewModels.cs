using System.ComponentModel.DataAnnotations;
using ExpenseTracker.Models;

namespace ExpenseTracker.ViewModels;

public class AdminUserFilterViewModel
{
    [StringLength(191)]
    public string? Search { get; set; }
}

public class AdminUserListItemViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsProtected { get; set; }
}

public class AdminUserIndexViewModel
{
    public string? Search { get; set; }
    public IReadOnlyList<AdminUserListItemViewModel> Users { get; set; } = [];
}

public class AdminUserCreateViewModel : IValidatableObject
{
    [Required, StringLength(100)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(191)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password)]
    [Display(Name = "Temporary password")]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = AppRoles.User;

    [Display(Name = "Active account")]
    public bool IsActive { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!AppRoles.All.Contains(Role))
        {
            yield return new ValidationResult("Select a valid role.", [nameof(Role)]);
        }
    }
}

public class AdminUserEditViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(191)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = AppRoles.User;

    [Display(Name = "Active account")]
    public bool IsActive { get; set; } = true;

    public int Version { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!AppRoles.All.Contains(Role))
        {
            yield return new ValidationResult("Select a valid role.", [nameof(Role)]);
        }
    }
}

public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }

    [Display(Name = "Active category")]
    public bool IsActive { get; set; } = true;

    public int Version { get; set; }
}

public class CategoryListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public int ExpenseCount { get; set; }
}
