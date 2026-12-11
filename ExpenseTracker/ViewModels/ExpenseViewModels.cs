using System.ComponentModel.DataAnnotations;
using ExpenseTracker.Helpers;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpenseTracker.ViewModels;

public class ExpenseFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    [Display(Name = "Expense title")]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required, Range(typeof(decimal), "0.01", "999999999999.99",
        ErrorMessage = "Amount must be between 0.01 and 999,999,999,999.99.")]
    [DataType(DataType.Currency)]
    public decimal Amount { get; set; }

    [Required, DataType(DataType.Date)]
    [Display(Name = "Expense date")]
    public DateTime ExpenseDate { get; set; } = DateTime.Today;

    [Required, Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Required, Display(Name = "Payment method")]
    public string PaymentMethod { get; set; } = string.Empty;

    public int Version { get; set; }
    public IReadOnlyList<SelectListItem> Categories { get; set; } = [];
    public IReadOnlyList<SelectListItem> PaymentMethods { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ExpenseDate.Date > DateTime.Today.AddDays(1))
        {
            yield return new ValidationResult(
                "Expense date cannot be more than one day in the future.",
                [nameof(ExpenseDate)]);
        }

        if (ExpenseDate.Date < new DateTime(2000, 1, 1))
        {
            yield return new ValidationResult(
                "Expense date must be on or after 1 January 2000.",
                [nameof(ExpenseDate)]);
        }

        if (!Models.PaymentMethods.All.Contains(PaymentMethod))
        {
            yield return new ValidationResult("Select a valid payment method.", [nameof(PaymentMethod)]);
        }
    }
}

public class ExpenseFilterViewModel : IValidatableObject
{
    [DataType(DataType.Date)]
    public DateTime? FromDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime? ToDate { get; set; }

    public int? CategoryId { get; set; }
    public string? PaymentMethod { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal? MinAmount { get; set; }

    [Range(typeof(decimal), "0", "999999999999.99")]
    public decimal? MaxAmount { get; set; }

    [StringLength(120)]
    public string? Title { get; set; }

    public string SortBy { get; set; } = "date_desc";

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FromDate.HasValue && ToDate.HasValue && FromDate.Value.Date > ToDate.Value.Date)
        {
            yield return new ValidationResult(
                "From date cannot be after to date.",
                [nameof(FromDate), nameof(ToDate)]);
        }

        if (MinAmount.HasValue && MaxAmount.HasValue && MinAmount > MaxAmount)
        {
            yield return new ValidationResult(
                "Minimum amount cannot exceed maximum amount.",
                [nameof(MinAmount), nameof(MaxAmount)]);
        }

        var allowedSorts = new[]
        {
            "date_asc", "date_desc", "amount_asc", "amount_desc",
            "category_asc", "category_desc", "created_asc", "created_desc"
        };
        if (!allowedSorts.Contains(SortBy))
        {
            SortBy = "date_desc";
        }
    }
}

public class ExpenseListItemViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class ExpenseListViewModel
{
    public ExpenseFilterViewModel Filter { get; set; } = new();
    public IReadOnlyList<ExpenseListItemViewModel> Items { get; set; } = [];
    public IReadOnlyList<SelectListItem> Categories { get; set; } = [];
    public IReadOnlyList<SelectListItem> PaymentMethods { get; set; } = [];
    public decimal FilteredTotal { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}

public class ExpenseDetailsViewModel : ExpenseListItemViewModel
{
    public DateTime UpdatedAt { get; set; }
}
