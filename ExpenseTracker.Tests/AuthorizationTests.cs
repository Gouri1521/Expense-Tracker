using ExpenseTracker.Controllers;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Authorization;

namespace ExpenseTracker.Tests;

public class AuthorizationTests
{
    [Fact]
    public void Admin_controllers_require_admin_role()
    {
        var attribute = Assert.Single(
            typeof(AdminUsersController).GetCustomAttributes(typeof(AuthorizeAttribute), true)
                .Cast<AuthorizeAttribute>());

        Assert.Equal(AppRoles.Admin, attribute.Roles);
    }

    [Fact]
    public void User_expense_controller_requires_user_role()
    {
        var attribute = Assert.Single(
            typeof(ExpensesController).GetCustomAttributes(typeof(AuthorizeAttribute), true)
                .Cast<AuthorizeAttribute>());

        Assert.Equal(AppRoles.User, attribute.Roles);
    }
}
