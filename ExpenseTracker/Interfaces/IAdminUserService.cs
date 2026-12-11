using ExpenseTracker.Helpers;
using ExpenseTracker.ViewModels;

namespace ExpenseTracker.Interfaces;

public interface IAdminUserService
{
    Task<AdminUserIndexViewModel> GetUsersAsync(string? search);
    Task<AdminUserEditViewModel?> GetForEditAsync(int id);
    Task<OperationResult> CreateAsync(AdminUserCreateViewModel model);
    Task<OperationResult> UpdateAsync(int currentAdminId, AdminUserEditViewModel model);
    Task<OperationResult> ToggleActiveAsync(int currentAdminId, int id);
    Task<OperationResult> DeleteAsync(int currentAdminId, int id);
}
