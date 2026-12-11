using ExpenseTracker.Helpers;
using ExpenseTracker.ViewModels;

namespace ExpenseTracker.Interfaces;

public interface IBudgetService
{
    Task<BudgetPageViewModel> GetPageAsync(int userId);
    Task<OperationResult> SaveAsync(int userId, BudgetFormViewModel model);
    Task<OperationResult> DeleteAsync(int userId, int budgetId);
}
