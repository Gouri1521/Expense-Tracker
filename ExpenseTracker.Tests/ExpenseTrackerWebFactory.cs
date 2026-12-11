using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ExpenseTracker.Tests;

public class ExpenseTrackerWebFactory : WebApplicationFactory<Program>
{
    private readonly InMemoryDatabaseRoot _databaseRoot = new();
    private readonly string _databaseName = $"ExpenseTrackerIntegration-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<ApplicationDbContext>();
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName, _databaseRoot));

            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<ApplicationUser>>();

            AddUser(db, hasher, "Integration User", "webuser@example.com", "User@123", true);
            AddUser(db, hasher, "Inactive User", "inactive@example.com", "User@123", false);
            db.SaveChanges();
        });
    }

    private static void AddUser(
        ApplicationDbContext db,
        IPasswordHasher<ApplicationUser> hasher,
        string name,
        string email,
        string password,
        bool active)
    {
        var now = DateTime.UtcNow;
        var user = new ApplicationUser
        {
            FullName = name,
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            Role = AppRoles.User,
            IsActive = active,
            CreatedAt = now,
            UpdatedAt = now
        };
        user.PasswordHash = hasher.HashPassword(user, password);
        db.Users.Add(user);
    }
}
