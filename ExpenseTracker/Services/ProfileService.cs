using ExpenseTracker.Data;
using ExpenseTracker.Helpers;
using ExpenseTracker.Interfaces;
using ExpenseTracker.Models;
using ExpenseTracker.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Services;

public class ProfileService(
    ApplicationDbContext db,
    IPasswordHasher<ApplicationUser> passwordHasher) : IProfileService
{
    public async Task<ProfileViewModel?> GetAsync(int userId) =>
        await db.Users.AsNoTracking()
            .Where(x => x.Id == userId)
            .Select(x => new ProfileViewModel
            {
                FullName = x.FullName,
                Email = x.Email,
                Role = x.Role,
                CreatedAt = x.CreatedAt,
                Version = x.Version
            })
            .SingleOrDefaultAsync();

    public async Task<OperationResult> UpdateAsync(int userId, ProfileViewModel model)
    {
        var user = await db.Users.SingleOrDefaultAsync(x => x.Id == userId);
        if (user is null)
            return OperationResult.Failure("Profile not found.");
        if (user.Version != model.Version)
            return OperationResult.Failure("Your profile changed elsewhere. Reload and try again.");

        var normalized = model.Email.Trim().ToUpperInvariant();
        if (user.NormalizedEmail == AppConstants.MainAdminEmail.ToUpperInvariant() &&
            normalized != user.NormalizedEmail)
            return OperationResult.Failure("The main administrator email address is protected.");
        if (await db.Users.AnyAsync(x => x.NormalizedEmail == normalized && x.Id != userId))
            return OperationResult.Failure("That email address is already registered.");

        user.FullName = model.FullName.Trim();
        user.Email = model.Email.Trim();
        user.NormalizedEmail = normalized;
        user.UpdatedAt = DateTime.UtcNow;
        user.Version++;

        try
        {
            await db.SaveChangesAsync();
            return OperationResult.Success("Profile updated. Sign in again to refresh your account details.");
        }
        catch (DbUpdateException)
        {
            return OperationResult.Failure("That email address is already registered.");
        }
    }

    public async Task<OperationResult> ChangePasswordAsync(int userId, ChangePasswordViewModel model)
    {
        var user = await db.Users.SingleOrDefaultAsync(x => x.Id == userId);
        if (user is null)
            return OperationResult.Failure("Profile not found.");

        var verification = passwordHasher.VerifyHashedPassword(
            user, user.PasswordHash, model.CurrentPassword);
        if (verification == PasswordVerificationResult.Failed)
            return OperationResult.Failure("The current password is incorrect.");

        user.PasswordHash = passwordHasher.HashPassword(user, model.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;
        user.Version++;
        await db.SaveChangesAsync();
        return OperationResult.Success("Password changed successfully.");
    }
}
