using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Tests;

internal static class TestDataFactory
{
    public static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    public static ApplicationUser AddUser(
        ApplicationDbContext db,
        string email = "user@example.com",
        string password = "User@123",
        string role = AppRoles.User,
        bool active = true)
    {
        var now = DateTime.UtcNow;
        var user = new ApplicationUser
        {
            FullName = "Test User",
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            Role = role,
            IsActive = active,
            CreatedAt = now,
            UpdatedAt = now
        };
        var hasher = new PasswordHasher<ApplicationUser>();
        user.PasswordHash = hasher.HashPassword(user, password);
        db.Users.Add(user);
        db.SaveChanges();
        return user;
    }

    public static Category AddCategory(ApplicationDbContext db, string name = "Food", bool active = true)
    {
        var category = new Category
        {
            Name = name,
            NormalizedName = name.ToUpperInvariant(),
            IsActive = active
        };
        db.Categories.Add(category);
        db.SaveChanges();
        return category;
    }

    public static Expense AddExpense(
        ApplicationDbContext db,
        int userId,
        int categoryId,
        decimal amount = 100m,
        DateTime? date = null)
    {
        var now = DateTime.UtcNow;
        var expense = new Expense
        {
            UserId = userId,
            CategoryId = categoryId,
            Title = "Test expense",
            Amount = amount,
            ExpenseDate = date ?? DateTime.Today,
            PaymentMethod = "Cash",
            CreatedAt = now,
            UpdatedAt = now
        };
        db.Expenses.Add(expense);
        db.SaveChanges();
        return expense;
    }
}
