namespace ExpenseTracker.ViewModels;

public class CategorySummaryViewModel
{
    public string Label { get; set; } = string.Empty;
    public decimal Total { get; set; }
}

public class UserDashboardViewModel
{
    public string FullName { get; set; } = string.Empty;
    public decimal CurrentMonthTotal { get; set; }
    public decimal TodayTotal { get; set; }
    public int ExpenseCount { get; set; }
    public decimal? MonthlyBudget { get; set; }
    public decimal? RemainingBudget { get; set; }
    public decimal BudgetUsagePercentage { get; set; }
    public string? HighestCategory { get; set; }
    public IReadOnlyList<ExpenseListItemViewModel> RecentExpenses { get; set; } = [];
    public IReadOnlyList<CategorySummaryViewModel> CategorySummary { get; set; } = [];
    public IReadOnlyList<CategorySummaryViewModel> MonthlySummary { get; set; } = [];
}

public class AdminDashboardViewModel
{
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int InactiveUsers { get; set; }
    public int TotalExpenses { get; set; }
    public int TotalCategories { get; set; }
    public IReadOnlyList<AdminUserListItemViewModel> RecentUsers { get; set; } = [];
}
