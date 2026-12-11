using ExpenseTracker.Models;
using ExpenseTracker.Services;
using ExpenseTracker.ViewModels;

namespace ExpenseTracker.Tests;

public class BudgetAndDashboardServiceTests
{
    [Fact]
    public async Task Duplicate_monthly_budget_is_rejected()
    {
        await using var db = TestDataFactory.CreateContext();
        var user = TestDataFactory.AddUser(db);
        db.MonthlyBudgets.Add(new MonthlyBudget
        {
            UserId = user.Id,
            Month = DateTime.Today.Month,
            Year = DateTime.Today.Year,
            Amount = 5000,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
        var service = new BudgetService(db);

        var result = await service.SaveAsync(user.Id, new BudgetFormViewModel
        {
            Month = DateTime.Today.Month,
            Year = DateTime.Today.Year,
            Amount = 6000
        });

        Assert.False(result.Succeeded);
        Assert.Single(db.MonthlyBudgets);
    }

    [Fact]
    public async Task Budget_page_calculates_spent_and_remaining_amounts()
    {
        await using var db = TestDataFactory.CreateContext();
        var user = TestDataFactory.AddUser(db);
        var category = TestDataFactory.AddCategory(db);
        TestDataFactory.AddExpense(db, user.Id, category.Id, 300m);
        TestDataFactory.AddExpense(db, user.Id, category.Id, 200m);
        db.MonthlyBudgets.Add(new MonthlyBudget
        {
            UserId = user.Id,
            Month = DateTime.Today.Month,
            Year = DateTime.Today.Year,
            Amount = 1000,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        var page = await new BudgetService(db).GetPageAsync(user.Id);

        var budget = Assert.Single(page.Budgets);
        Assert.Equal(500m, budget.Spent);
        Assert.Equal(500m, budget.Remaining);
        Assert.Equal(50m, budget.UsagePercentage);
    }

    [Fact]
    public async Task Dashboard_calculates_current_month_total()
    {
        await using var db = TestDataFactory.CreateContext();
        var user = TestDataFactory.AddUser(db);
        var category = TestDataFactory.AddCategory(db);
        TestDataFactory.AddExpense(db, user.Id, category.Id, 150m);
        TestDataFactory.AddExpense(db, user.Id, category.Id, 75m);
        TestDataFactory.AddExpense(db, user.Id, category.Id, 999m, DateTime.Today.AddMonths(-2));

        var dashboard = await new DashboardService(db).GetUserDashboardAsync(user.Id);

        Assert.Equal(225m, dashboard.CurrentMonthTotal);
    }
}
