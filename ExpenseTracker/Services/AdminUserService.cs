using ExpenseTracker.Data;
using ExpenseTracker.Helpers;
using ExpenseTracker.Interfaces;
using ExpenseTracker.Models;
using ExpenseTracker.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Services;

public class AdminUserService(
    ApplicationDbContext db,
    IPasswordHasher<ApplicationUser> passwordHasher) : IAdminUserService
{
    private static readonly string MainAdminNormalizedEmail = AppConstants.MainAdminEmail.ToUpperInvariant();

    public async Task<AdminUserIndexViewModel> GetUsersAsync(string? search)
    {
        var query = db.Users.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var value = search.Trim();
            query = query.Where(x => x.FullName.Contains(value) || x.Email.Contains(value));
        }

        return new AdminUserIndexViewModel
        {
            Search = search,
            Users = await query.OrderBy(x => x.FullName)
                .Select(x => new AdminUserListItemViewModel
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    Role = x.Role,
                    IsActive = x.IsActive,
                    CreatedAt = x.CreatedAt,
                    IsProtected = x.NormalizedEmail == MainAdminNormalizedEmail
                })
                .ToListAsync()
        };
    }

    public async Task<AdminUserEditViewModel?> GetForEditAsync(int id) =>
        await db.Users.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new AdminUserEditViewModel
            {
                Id = x.Id,
                FullName = x.FullName,
                Email = x.Email,
                Role = x.Role,
                IsActive = x.IsActive,
                Version = x.Version
            })
            .SingleOrDefaultAsync();

    public async Task<OperationResult> CreateAsync(AdminUserCreateViewModel model)
    {
        var normalizedEmail = NormalizeEmail(model.Email);
        if (await db.Users.AnyAsync(x => x.NormalizedEmail == normalizedEmail))
            return OperationResult.Failure("That email address is already registered.");
        if (!AppRoles.All.Contains(model.Role))
            return OperationResult.Failure("Select a valid role.");

        var now = DateTime.UtcNow;
        var user = new ApplicationUser
        {
            FullName = model.FullName.Trim(),
            Email = model.Email.Trim(),
            NormalizedEmail = normalizedEmail,
            Role = model.Role,
            IsActive = model.IsActive,
            CreatedAt = now,
            UpdatedAt = now
        };
        user.PasswordHash = passwordHasher.HashPassword(user, model.Password);
        db.Users.Add(user);

        try
        {
            await db.SaveChangesAsync();
            return OperationResult.Success("User created. Share the temporary password securely.");
        }
        catch (DbUpdateException)
        {
            return OperationResult.Failure("That email address is already registered.");
        }
    }

    public async Task<OperationResult> UpdateAsync(int currentAdminId, AdminUserEditViewModel model)
    {
        var user = await db.Users.SingleOrDefaultAsync(x => x.Id == model.Id);
        if (user is null)
            return OperationResult.Failure("User not found.");
        if (user.Version != model.Version)
            return OperationResult.Failure("This user was changed elsewhere. Reload and try again.");
        if (!AppRoles.All.Contains(model.Role))
            return OperationResult.Failure("Select a valid role.");
        if (user.Id == currentAdminId && (!model.IsActive || model.Role != AppRoles.Admin))
            return OperationResult.Failure("You cannot deactivate your own session or remove your own administrator role.");
        if (user.NormalizedEmail == MainAdminNormalizedEmail &&
            (!model.IsActive || model.Role != AppRoles.Admin))
            return OperationResult.Failure("The main administrator must remain an active administrator.");

        var normalizedEmail = NormalizeEmail(model.Email);
        if (user.NormalizedEmail == MainAdminNormalizedEmail &&
            normalizedEmail != MainAdminNormalizedEmail)
            return OperationResult.Failure("The main administrator email address is protected.");
        if (await db.Users.AnyAsync(x => x.NormalizedEmail == normalizedEmail && x.Id != model.Id))
            return OperationResult.Failure("That email address is already registered.");

        user.FullName = model.FullName.Trim();
        user.Email = model.Email.Trim();
        user.NormalizedEmail = normalizedEmail;
        user.Role = model.Role;
        user.IsActive = model.IsActive;
        user.UpdatedAt = DateTime.UtcNow;
        user.Version++;

        try
        {
            await db.SaveChangesAsync();
            return OperationResult.Success("User updated.");
        }
        catch (DbUpdateConcurrencyException)
        {
            return OperationResult.Failure("This user was changed elsewhere. Reload and try again.");
        }
        catch (DbUpdateException)
        {
            return OperationResult.Failure("That email address is already registered.");
        }
    }

    public async Task<OperationResult> ToggleActiveAsync(int currentAdminId, int id)
    {
        var user = await db.Users.SingleOrDefaultAsync(x => x.Id == id);
        if (user is null)
            return OperationResult.Failure("User not found.");
        if (user.Id == currentAdminId && user.IsActive)
            return OperationResult.Failure("You cannot deactivate your own active session.");
        if (user.NormalizedEmail == MainAdminNormalizedEmail && user.IsActive)
            return OperationResult.Failure("The main administrator cannot be deactivated.");

        user.IsActive = !user.IsActive;
        user.UpdatedAt = DateTime.UtcNow;
        user.Version++;
        await db.SaveChangesAsync();
        return OperationResult.Success(user.IsActive ? "User activated." : "User deactivated.");
    }

    public async Task<OperationResult> DeleteAsync(int currentAdminId, int id)
    {
        var user = await db.Users.SingleOrDefaultAsync(x => x.Id == id);
        if (user is null)
            return OperationResult.Failure("User not found.");
        if (user.Id == currentAdminId)
            return OperationResult.Failure("You cannot delete your own account.");
        if (user.NormalizedEmail == MainAdminNormalizedEmail)
            return OperationResult.Failure("The main administrator account is protected.");

        try
        {
            var expenses = await db.Expenses.Where(x => x.UserId == id).ToListAsync();
            var budgets = await db.MonthlyBudgets.Where(x => x.UserId == id).ToListAsync();
            db.Expenses.RemoveRange(expenses);
            db.MonthlyBudgets.RemoveRange(budgets);
            db.Users.Remove(user);
            await db.SaveChangesAsync();
            return OperationResult.Success("User and associated records were safely removed.");
        }
        catch (DbUpdateException)
        {
            return OperationResult.Failure("The user could not be removed because related data is in use.");
        }
    }

    private static string NormalizeEmail(string email) => email.Trim().ToUpperInvariant();
}
