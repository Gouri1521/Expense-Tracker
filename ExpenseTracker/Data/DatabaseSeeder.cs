using ExpenseTracker.Helpers;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Data;

public class DatabaseSeeder(
    ApplicationDbContext db,
    IPasswordHasher<ApplicationUser> passwordHasher,
    ILogger<DatabaseSeeder> logger)
{
    public async Task SeedAsync()
    {
        await SeedCategoriesAsync();
        await SeedUsersAsync();
        await SeedExpensesAsync();
        logger.LogInformation("Expense Tracker seed verification completed.");
    }

    private async Task SeedCategoriesAsync()
    {
        if (await db.Categories.AnyAsync())
            return;

        var categories = new[]
        {
            ("Food", "Meals, groceries and refreshments"),
            ("Travel", "Transport, fuel and travel"),
            ("Shopping", "Personal and household purchases"),
            ("Bills", "Utilities, rent and subscriptions"),
            ("Healthcare", "Medical and wellness expenses"),
            ("Education", "Courses, books and learning"),
            ("Entertainment", "Movies, games and recreation"),
            ("Other", "Expenses that do not fit another category")
        };

        db.Categories.AddRange(categories.Select(x => new Category
        {
            Name = x.Item1,
            NormalizedName = x.Item1.ToUpperInvariant(),
            Description = x.Item2,
            IsActive = true
        }));
        await db.SaveChangesAsync();
    }

    private async Task SeedUsersAsync()
    {
        await CreateUserIfMissingAsync(
            "Main Administrator", AppConstants.MainAdminEmail, "Admin@123", AppRoles.Admin);
        await CreateUserIfMissingAsync(
            "Demo User One", "user1@expensetracker.com", "User@123", AppRoles.User);
        await CreateUserIfMissingAsync(
            "Demo User Two", "user2@expensetracker.com", "User@123", AppRoles.User);
    }

    private async Task CreateUserIfMissingAsync(string name, string email, string password, string role)
    {
        var normalizedEmail = email.ToUpperInvariant();
        if (await db.Users.AnyAsync(x => x.NormalizedEmail == normalizedEmail))
            return;

        var now = DateTime.UtcNow;
        var user = new ApplicationUser
        {
            FullName = name,
            Email = email,
            NormalizedEmail = normalizedEmail,
            Role = role,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };
        user.PasswordHash = passwordHasher.HashPassword(user, password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }

    private async Task SeedExpensesAsync()
    {
        var demoUsers = await db.Users
            .Where(x => x.NormalizedEmail == "USER1@EXPENSETRACKER.COM" ||
                        x.NormalizedEmail == "USER2@EXPENSETRACKER.COM")
            .ToListAsync();
        if (demoUsers.Count == 0)
            return;

        var categories = await db.Categories.ToDictionaryAsync(x => x.NormalizedName, x => x.Id);
        var now = DateTime.UtcNow;

        foreach (var user in demoUsers)
        {
            if (await db.Expenses.AnyAsync(x => x.UserId == user.Id))
                continue;

            db.Expenses.AddRange(
                NewExpense(user.Id, categories["FOOD"], "Lunch", 250m, DateTime.Today, "UPI", now),
                NewExpense(user.Id, categories["TRAVEL"], "Local transport", 180m, DateTime.Today.AddDays(-1), "Cash", now),
                NewExpense(user.Id, categories["BILLS"], "Mobile recharge", 499m, DateTime.Today.AddDays(-4), "Debit Card", now),
                NewExpense(user.Id, categories["ENTERTAINMENT"], "Movie", 350m, DateTime.Today.AddDays(-8), "Credit Card", now));
        }

        await db.SaveChangesAsync();
    }

    private static Expense NewExpense(
        int userId, int categoryId, string title, decimal amount,
        DateTime date, string paymentMethod, DateTime now) =>
        new()
        {
            UserId = userId,
            CategoryId = categoryId,
            Title = title,
            Amount = amount,
            ExpenseDate = date,
            PaymentMethod = paymentMethod,
            CreatedAt = now,
            UpdatedAt = now
        };
}
