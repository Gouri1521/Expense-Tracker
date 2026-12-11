using ExpenseTracker.Data;
using ExpenseTracker.Helpers;
using ExpenseTracker.Interfaces;
using ExpenseTracker.Models;
using ExpenseTracker.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Services;

public class BudgetService(ApplicationDbContext db) : IBudgetService
{
    public async Task<BudgetPageViewModel> GetPageAsync(int userId)
    {
        var budgets = await db.MonthlyBudgets.AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.Year).ThenByDescending(x => x.Month)
            .Select(x => new BudgetListItemViewModel
            {
                Id = x.Id,
                Month = x.Month,
                Year = x.Year,
                Amount = x.Amount,
                Version = x.Version,
                Spent = db.Expenses
                    .Where(e => e.UserId == userId &&
                                e.ExpenseDate.Year == x.Year &&
                                e.ExpenseDate.Month == x.Month)
                    .Sum(e => (decimal?)e.Amount) ?? 0
            })
            .ToListAsync();

        return new BudgetPageViewModel { Budgets = budgets };
    }

    public async Task<OperationResult> SaveAsync(int userId, BudgetFormViewModel model)
    {
        if (model.Amount <= 0 || model.Amount > AppConstants.MaximumMoney)
            return OperationResult.Failure("Enter a valid budget amount greater than zero.");

        var duplicate = await db.MonthlyBudgets.AnyAsync(x =>
            x.UserId == userId && x.Year == model.Year && x.Month == model.Month && x.Id != model.Id);
        if (duplicate)
            return OperationResult.Failure("A budget already exists for that month.");

        if (model.Id == 0)
        {
            var now = DateTime.UtcNow;
            db.MonthlyBudgets.Add(new MonthlyBudget
            {
                UserId = userId,
                Month = model.Month,
                Year = model.Year,
                Amount = model.Amount,
                CreatedAt = now,
                UpdatedAt = now
            });
        }
        else
        {
            var budget = await db.MonthlyBudgets
                .SingleOrDefaultAsync(x => x.Id == model.Id && x.UserId == userId);
            if (budget is null)
                return OperationResult.Failure("Budget not found.");
            if (budget.Version != model.Version)
                return OperationResult.Failure("This budget was changed elsewhere. Reload and try again.");

            budget.Month = model.Month;
            budget.Year = model.Year;
            budget.Amount = model.Amount;
            budget.UpdatedAt = DateTime.UtcNow;
            budget.Version++;
        }

        try
        {
            await db.SaveChangesAsync();
            return OperationResult.Success(model.Id == 0 ? "Budget added." : "Budget updated.");
        }
        catch (DbUpdateException)
        {
            return OperationResult.Failure("A budget already exists for that month, or the data could not be saved.");
        }
    }

    public async Task<OperationResult> DeleteAsync(int userId, int budgetId)
    {
        var budget = await db.MonthlyBudgets
            .SingleOrDefaultAsync(x => x.Id == budgetId && x.UserId == userId);
        if (budget is null)
            return OperationResult.Failure("Budget not found.");

        db.MonthlyBudgets.Remove(budget);
        await db.SaveChangesAsync();
        return OperationResult.Success("Budget removed.");
    }
}
