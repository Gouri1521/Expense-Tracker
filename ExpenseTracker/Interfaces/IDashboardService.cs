using ExpenseTracker.ViewModels;

namespace ExpenseTracker.Interfaces;

public interface IDashboardService
{
    Task<UserDashboardViewModel> GetUserDashboardAsync(int userId);
    Task<AdminDashboardViewModel> GetAdminDashboardAsync();
}
