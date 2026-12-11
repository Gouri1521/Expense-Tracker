using ExpenseTracker.Data;
using ExpenseTracker.Helpers;
using ExpenseTracker.Interfaces;
using ExpenseTracker.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Services;

public class DashboardService(ApplicationDbContext db) : IDashboardService
{
    public async Task<UserDashboardViewModel> GetUserDashboardAsync(int userId)
    {
        var today = DateTime.Today;
        var monthStart = new DateTime(today.Year, today.Month, 1);
        var nextMonth = monthStart.AddMonths(1);
        var sixMonthsAgo = monthStart.AddMonths(-5);

        var user = await db.Users.AsNoTracking().SingleAsync(x => x.Id == userId);
        var monthExpenses = db.Expenses.AsNoTracking()
            .Where(x => x.UserId == userId && x.ExpenseDate >= monthStart && x.ExpenseDate < nextMonth);

        var monthTotal = await monthExpenses.SumAsync(x => (decimal?)x.Amount) ?? 0;
        var budget = await db.MonthlyBudgets.AsNoTracking()
            .Where(x => x.UserId == userId && x.Year == today.Year && x.Month == today.Month)
            .Select(x => (decimal?)x.Amount)
            .SingleOrDefaultAsync();

        var categorySummary = await monthExpenses
            .GroupBy(x => x.Category!.Name)
            .Select(g => new CategorySummaryViewModel { Label = g.Key, Total = g.Sum(x => x.Amount) })
            .OrderByDescending(x => x.Total)
            .ToListAsync();

        var rawMonthly = await db.Expenses.AsNoTracking()
            .Where(x => x.UserId == userId && x.ExpenseDate >= sixMonthsAgo && x.ExpenseDate < nextMonth)
            .GroupBy(x => new { x.ExpenseDate.Year, x.ExpenseDate.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(x => x.Amount) })
            .ToListAsync();

        var monthlySummary = Enumerable.Range(0, 6)
            .Select(i => sixMonthsAgo.AddMonths(i))
            .Select(date => new CategorySummaryViewModel
            {
                Label = date.ToString("MMM yyyy"),
                Total = rawMonthly.FirstOrDefault(x => x.Year == date.Year && x.Month == date.Month)?.Total ?? 0
            })
            .ToList();

        return new UserDashboardViewModel
        {
            FullName = user.FullName,
            CurrentMonthTotal = monthTotal,
            TodayTotal = await db.Expenses.AsNoTracking()
                .Where(x => x.UserId == userId && x.ExpenseDate == today)
                .SumAsync(x => (decimal?)x.Amount) ?? 0,
            ExpenseCount = await db.Expenses.CountAsync(x => x.UserId == userId),
            MonthlyBudget = budget,
            RemainingBudget = budget.HasValue ? budget.Value - monthTotal : null,
            BudgetUsagePercentage = budget is > 0 ? Math.Min(monthTotal / budget.Value * 100, 100) : 0,
            HighestCategory = categorySummary.FirstOrDefault()?.Label,
            CategorySummary = categorySummary,
            MonthlySummary = monthlySummary,
            RecentExpenses = await db.Expenses.AsNoTracking()
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.ExpenseDate).ThenByDescending(x => x.Id)
                .Take(5)
                .Select(x => new ExpenseListItemViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    Amount = x.Amount,
                    ExpenseDate = x.ExpenseDate,
                    PaymentMethod = x.PaymentMethod,
                    CategoryName = x.Category!.Name,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync()
        };
    }

    public async Task<AdminDashboardViewModel> GetAdminDashboardAsync()
    {
        var totalUsers = await db.Users.CountAsync();
        return new AdminDashboardViewModel
        {
            TotalUsers = totalUsers,
            ActiveUsers = await db.Users.CountAsync(x => x.IsActive),
            InactiveUsers = await db.Users.CountAsync(x => !x.IsActive),
            TotalExpenses = await db.Expenses.CountAsync(),
            TotalCategories = await db.Categories.CountAsync(),
            RecentUsers = await db.Users.AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .Take(5)
                .Select(x => new AdminUserListItemViewModel
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    Role = x.Role,
                    IsActive = x.IsActive,
                    CreatedAt = x.CreatedAt,
                    IsProtected = x.NormalizedEmail == AppConstants.MainAdminEmail.ToUpper()
                })
                .ToListAsync()
        };
    }
}
