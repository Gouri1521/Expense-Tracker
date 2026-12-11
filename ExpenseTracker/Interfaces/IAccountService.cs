using ExpenseTracker.Models;

namespace ExpenseTracker.Interfaces;

public interface IAccountService
{
    Task<ApplicationUser?> ValidateCredentialsAsync(string email, string password);
}
