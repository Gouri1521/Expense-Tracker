using ExpenseTracker.Helpers;
using ExpenseTracker.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpenseTracker.Interfaces;

public interface IExpenseService
{
    Task<ExpenseListViewModel> GetListAsync(int userId, ExpenseFilterViewModel filter);
    Task<ExpenseDetailsViewModel?> GetDetailsAsync(int userId, int expenseId);
    Task<ExpenseFormViewModel?> GetForEditAsync(int userId, int expenseId);
    Task PopulateChoicesAsync(ExpenseFormViewModel model, bool includeInactiveSelected = false);
    Task<OperationResult<int>> CreateAsync(int userId, ExpenseFormViewModel model);
    Task<OperationResult> UpdateAsync(int userId, ExpenseFormViewModel model);
    Task<OperationResult> DeleteAsync(int userId, int expenseId);
    Task<IReadOnlyList<SelectListItem>> GetActiveCategoryItemsAsync();
}
