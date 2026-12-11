using System.ComponentModel.DataAnnotations;
using ExpenseTracker.Helpers;

namespace ExpenseTracker.ViewModels;

public class BudgetFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required, Range(1, 12)]
    public int Month { get; set; } = DateTime.Today.Month;

    [Required, Range(2000, 2100)]
    public int Year { get; set; } = DateTime.Today.Year;

    [Required, Range(typeof(decimal), "0.01", "999999999999.99",
        ErrorMessage = "Budget must be between 0.01 and 999,999,999,999.99.")]
    public decimal Amount { get; set; }

    public int Version { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Month is < 1 or > 12 || Year is < 2000 or > 2100)
            yield break;

        var selected = new DateTime(Year, Month, 1);
        if (selected > new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddYears(5))
        {
            yield return new ValidationResult(
                "A budget cannot be set more than five years ahead.",
                [nameof(Month), nameof(Year)]);
        }
    }
}

public class BudgetPageViewModel
{
    public BudgetFormViewModel Form { get; set; } = new();
    public IReadOnlyList<BudgetListItemViewModel> Budgets { get; set; } = [];
}

public class BudgetListItemViewModel
{
    public int Id { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal Amount { get; set; }
    public decimal Spent { get; set; }
    public decimal Remaining => Amount - Spent;
    public decimal UsagePercentage => Amount <= 0 ? 0 : Math.Min(Spent / Amount * 100, 100);
    public int Version { get; set; }
}
