using ExpenseTracker.Helpers;
using ExpenseTracker.Models;
using ExpenseTracker.Services;
using ExpenseTracker.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTracker.Tests;

public class AdminAndCategoryServiceTests
{
    [Fact]
    public async Task Duplicate_user_email_is_rejected_case_insensitively()
    {
        await using var db = TestDataFactory.CreateContext();
        TestDataFactory.AddUser(db, "person@example.com");
        var service = new AdminUserService(db, new PasswordHasher<ApplicationUser>());

        var result = await service.CreateAsync(new AdminUserCreateViewModel
        {
            FullName = "Another Person",
            Email = "PERSON@example.com",
            Password = "Temp@123",
            Role = AppRoles.User,
            IsActive = true
        });

        Assert.False(result.Succeeded);
        Assert.Single(db.Users);
    }

    [Fact]
    public async Task Main_administrator_cannot_be_deleted()
    {
        await using var db = TestDataFactory.CreateContext();
        var mainAdmin = TestDataFactory.AddUser(
            db, AppConstants.MainAdminEmail, role: AppRoles.Admin);
        var anotherAdmin = TestDataFactory.AddUser(
            db, "admin2@example.com", role: AppRoles.Admin);
        var service = new AdminUserService(db, new PasswordHasher<ApplicationUser>());

        var result = await service.DeleteAsync(anotherAdmin.Id, mainAdmin.Id);

        Assert.False(result.Succeeded);
        Assert.Contains(db.Users, x => x.Id == mainAdmin.Id);
    }

    [Fact]
    public async Task Deleting_user_safely_removes_owned_expenses_and_budgets()
    {
        await using var db = TestDataFactory.CreateContext();
        var admin = TestDataFactory.AddUser(db, "admin2@example.com", role: AppRoles.Admin);
        var user = TestDataFactory.AddUser(db, "member@example.com");
        var category = TestDataFactory.AddCategory(db);
        TestDataFactory.AddExpense(db, user.Id, category.Id);
        db.MonthlyBudgets.Add(new MonthlyBudget
        {
            UserId = user.Id,
            Month = DateTime.Today.Month,
            Year = DateTime.Today.Year,
            Amount = 1000,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
        var service = new AdminUserService(db, new PasswordHasher<ApplicationUser>());

        var result = await service.DeleteAsync(admin.Id, user.Id);

        Assert.True(result.Succeeded);
        Assert.DoesNotContain(db.Users, x => x.Id == user.Id);
        Assert.Empty(db.Expenses);
        Assert.Empty(db.MonthlyBudgets);
        Assert.Single(db.Categories);
    }

    [Fact]
    public async Task Duplicate_category_name_is_rejected_case_insensitively()
    {
        await using var db = TestDataFactory.CreateContext();
        TestDataFactory.AddCategory(db, "Food");
        var service = new CategoryService(db);

        var result = await service.CreateAsync(new CategoryFormViewModel { Name = " food " });

        Assert.False(result.Succeeded);
        Assert.Single(db.Categories);
    }

    [Fact]
    public async Task Category_with_expenses_cannot_be_deleted()
    {
        await using var db = TestDataFactory.CreateContext();
        var user = TestDataFactory.AddUser(db);
        var category = TestDataFactory.AddCategory(db);
        TestDataFactory.AddExpense(db, user.Id, category.Id);
        var service = new CategoryService(db);

        var result = await service.DeleteAsync(category.Id);

        Assert.False(result.Succeeded);
        Assert.Contains(db.Categories, x => x.Id == category.Id);
    }
}
