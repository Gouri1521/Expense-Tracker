using ExpenseTracker.Helpers;
using ExpenseTracker.ViewModels;

namespace ExpenseTracker.Interfaces;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryListItemViewModel>> GetAllAsync();
    Task<CategoryFormViewModel?> GetForEditAsync(int id);
    Task<OperationResult> CreateAsync(CategoryFormViewModel model);
    Task<OperationResult> UpdateAsync(CategoryFormViewModel model);
    Task<OperationResult> ToggleActiveAsync(int id);
    Task<OperationResult> DeleteAsync(int id);
}
