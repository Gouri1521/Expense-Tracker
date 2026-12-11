using ExpenseTracker.Services;
using ExpenseTracker.ViewModels;

namespace ExpenseTracker.Tests;

public class ExpenseServiceTests
{
    [Fact]
    public async Task Valid_expense_is_added_for_current_user()
    {
        await using var db = TestDataFactory.CreateContext();
        var user = TestDataFactory.AddUser(db);
        var category = TestDataFactory.AddCategory(db);
        var service = new ExpenseService(db);

        var result = await service.CreateAsync(user.Id, ValidForm(category.Id, 125.50m));

        Assert.True(result.Succeeded);
        var expense = Assert.Single(db.Expenses);
        Assert.Equal(user.Id, expense.UserId);
        Assert.Equal(125.50m, expense.Amount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Non_positive_amount_is_rejected(decimal amount)
    {
        await using var db = TestDataFactory.CreateContext();
        var user = TestDataFactory.AddUser(db);
        var category = TestDataFactory.AddCategory(db);
        var service = new ExpenseService(db);

        var result = await service.CreateAsync(user.Id, ValidForm(category.Id, amount));

        Assert.False(result.Succeeded);
        Assert.Empty(db.Expenses);
    }

    [Fact]
    public async Task User_cannot_read_or_update_another_users_expense()
    {
        await using var db = TestDataFactory.CreateContext();
        var owner = TestDataFactory.AddUser(db, "owner@example.com");
        var other = TestDataFactory.AddUser(db, "other@example.com");
        var category = TestDataFactory.AddCategory(db);
        var expense = TestDataFactory.AddExpense(db, owner.Id, category.Id);
        var service = new ExpenseService(db);

        var details = await service.GetDetailsAsync(other.Id, expense.Id);
        var updateModel = ValidForm(category.Id, 999m);
        updateModel.Id = expense.Id;
        updateModel.Version = expense.Version;
        var update = await service.UpdateAsync(other.Id, updateModel);

        Assert.Null(details);
        Assert.False(update.Succeeded);
        Assert.Equal(100m, db.Expenses.Single().Amount);
    }

    private static ExpenseFormViewModel ValidForm(int categoryId, decimal amount) => new()
    {
        Title = "Groceries",
        Amount = amount,
        ExpenseDate = DateTime.Today,
        CategoryId = categoryId,
        PaymentMethod = "UPI"
    };
}
