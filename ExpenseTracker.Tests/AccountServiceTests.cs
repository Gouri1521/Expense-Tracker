using ExpenseTracker.Models;
using ExpenseTracker.Services;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTracker.Tests;

public class AccountServiceTests
{
    [Fact]
    public async Task Valid_credentials_return_active_user()
    {
        await using var db = TestDataFactory.CreateContext();
        var expected = TestDataFactory.AddUser(db);
        var service = new AccountService(db, new PasswordHasher<ApplicationUser>());

        var actual = await service.ValidateCredentialsAsync("USER@example.com", "User@123");

        Assert.NotNull(actual);
        Assert.Equal(expected.Id, actual.Id);
    }

    [Fact]
    public async Task Invalid_password_returns_null()
    {
        await using var db = TestDataFactory.CreateContext();
        TestDataFactory.AddUser(db);
        var service = new AccountService(db, new PasswordHasher<ApplicationUser>());

        var actual = await service.ValidateCredentialsAsync("user@example.com", "wrong-password");

        Assert.Null(actual);
    }

    [Fact]
    public async Task Inactive_user_cannot_log_in()
    {
        await using var db = TestDataFactory.CreateContext();
        TestDataFactory.AddUser(db, active: false);
        var service = new AccountService(db, new PasswordHasher<ApplicationUser>());

        var actual = await service.ValidateCredentialsAsync("user@example.com", "User@123");

        Assert.Null(actual);
    }
}
