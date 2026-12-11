using ExpenseTracker.Helpers;
using ExpenseTracker.ViewModels;

namespace ExpenseTracker.Interfaces;

public interface IProfileService
{
    Task<ProfileViewModel?> GetAsync(int userId);
    Task<OperationResult> UpdateAsync(int userId, ProfileViewModel model);
    Task<OperationResult> ChangePasswordAsync(int userId, ChangePasswordViewModel model);
}
