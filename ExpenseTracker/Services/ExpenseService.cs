using ExpenseTracker.Data;
using ExpenseTracker.Helpers;
using ExpenseTracker.Interfaces;
using ExpenseTracker.Models;
using ExpenseTracker.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Services;

public class ExpenseService(ApplicationDbContext db) : IExpenseService
{
    public async Task<ExpenseListViewModel> GetListAsync(int userId, ExpenseFilterViewModel filter)
    {
        var query = db.Expenses.AsNoTracking()
            .Where(x => x.UserId == userId)
            .Include(x => x.Category)
            .AsQueryable();

        if (filter.FromDate.HasValue)
            query = query.Where(x => x.ExpenseDate >= filter.FromDate.Value.Date);
        if (filter.ToDate.HasValue)
            query = query.Where(x => x.ExpenseDate <= filter.ToDate.Value.Date);
        if (filter.CategoryId.HasValue)
            query = query.Where(x => x.CategoryId == filter.CategoryId.Value);
        if (!string.IsNullOrWhiteSpace(filter.PaymentMethod))
            query = query.Where(x => x.PaymentMethod == filter.PaymentMethod);
        if (filter.MinAmount.HasValue)
            query = query.Where(x => x.Amount >= filter.MinAmount.Value);
        if (filter.MaxAmount.HasValue)
            query = query.Where(x => x.Amount <= filter.MaxAmount.Value);
        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            var title = filter.Title.Trim();
            query = query.Where(x => x.Title.Contains(title));
        }

        query = filter.SortBy switch
        {
            "date_asc" => query.OrderBy(x => x.ExpenseDate).ThenBy(x => x.Id),
            "amount_asc" => query.OrderBy(x => x.Amount).ThenByDescending(x => x.ExpenseDate),
            "amount_desc" => query.OrderByDescending(x => x.Amount).ThenByDescending(x => x.ExpenseDate),
            "category_asc" => query.OrderBy(x => x.Category!.Name).ThenByDescending(x => x.ExpenseDate),
            "category_desc" => query.OrderByDescending(x => x.Category!.Name).ThenByDescending(x => x.ExpenseDate),
            "created_asc" => query.OrderBy(x => x.CreatedAt),
            "created_desc" => query.OrderByDescending(x => x.CreatedAt),
            _ => query.OrderByDescending(x => x.ExpenseDate).ThenByDescending(x => x.Id)
        };

        var totalCount = await query.CountAsync();
        var filteredTotal = await query.SumAsync(x => (decimal?)x.Amount) ?? 0;
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)AppConstants.PageSize));
        filter.Page = Math.Clamp(filter.Page, 1, totalPages);

        var items = await query
            .Skip((filter.Page - 1) * AppConstants.PageSize)
            .Take(AppConstants.PageSize)
            .Select(x => new ExpenseListItemViewModel
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                Amount = x.Amount,
                ExpenseDate = x.ExpenseDate,
                PaymentMethod = x.PaymentMethod,
                CategoryName = x.Category!.Name,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return new ExpenseListViewModel
        {
            Filter = filter,
            Items = items,
            Categories = await GetAllCategoryItemsAsync(),
            PaymentMethods = BuildPaymentItems(),
            FilteredTotal = filteredTotal,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<ExpenseDetailsViewModel?> GetDetailsAsync(int userId, int expenseId) =>
        await db.Expenses.AsNoTracking()
            .Where(x => x.Id == expenseId && x.UserId == userId)
            .Select(x => new ExpenseDetailsViewModel
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                Amount = x.Amount,
                ExpenseDate = x.ExpenseDate,
                PaymentMethod = x.PaymentMethod,
                CategoryName = x.Category!.Name,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .SingleOrDefaultAsync();

    public async Task<ExpenseFormViewModel?> GetForEditAsync(int userId, int expenseId)
    {
        var model = await db.Expenses.AsNoTracking()
            .Where(x => x.Id == expenseId && x.UserId == userId)
            .Select(x => new ExpenseFormViewModel
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                Amount = x.Amount,
                ExpenseDate = x.ExpenseDate,
                PaymentMethod = x.PaymentMethod,
                CategoryId = x.CategoryId,
                Version = x.Version
            })
            .SingleOrDefaultAsync();

        if (model is not null)
            await PopulateChoicesAsync(model, true);

        return model;
    }

    public async Task PopulateChoicesAsync(ExpenseFormViewModel model, bool includeInactiveSelected = false)
    {
        var categories = db.Categories.AsNoTracking()
            .Where(x => x.IsActive || (includeInactiveSelected && x.Id == model.CategoryId))
            .OrderBy(x => x.Name);

        model.Categories = await categories
            .Select(x => new SelectListItem(x.Name + (x.IsActive ? "" : " (inactive)"), x.Id.ToString()))
            .ToListAsync();
        model.PaymentMethods = BuildPaymentItems();
    }

    public async Task<OperationResult<int>> CreateAsync(int userId, ExpenseFormViewModel model)
    {
        var validation = await ValidateBusinessRulesAsync(model);
        if (!validation.Succeeded)
            return OperationResult<int>.Failure(validation.Message);

        var now = DateTime.UtcNow;
        var expense = new Expense
        {
            Title = model.Title.Trim(),
            Description = CleanOptional(model.Description),
            Amount = model.Amount,
            ExpenseDate = model.ExpenseDate.Date,
            PaymentMethod = model.PaymentMethod,
            CategoryId = model.CategoryId,
            UserId = userId,
            CreatedAt = now,
            UpdatedAt = now
        };

        db.Expenses.Add(expense);
        await db.SaveChangesAsync();
        return OperationResult<int>.Success(expense.Id, "Expense added successfully.");
    }

    public async Task<OperationResult> UpdateAsync(int userId, ExpenseFormViewModel model)
    {
        var expense = await db.Expenses.SingleOrDefaultAsync(x => x.Id == model.Id && x.UserId == userId);
        if (expense is null)
            return OperationResult.Failure("Expense not found.");
        if (expense.Version != model.Version)
            return OperationResult.Failure("This expense was changed elsewhere. Reload the page and try again.");

        var validation = await ValidateBusinessRulesAsync(model, expense.CategoryId);
        if (!validation.Succeeded)
            return validation;

        expense.Title = model.Title.Trim();
        expense.Description = CleanOptional(model.Description);
        expense.Amount = model.Amount;
        expense.ExpenseDate = model.ExpenseDate.Date;
        expense.PaymentMethod = model.PaymentMethod;
        expense.CategoryId = model.CategoryId;
        expense.UpdatedAt = DateTime.UtcNow;
        expense.Version++;

        try
        {
            await db.SaveChangesAsync();
            return OperationResult.Success("Expense updated successfully.");
        }
        catch (DbUpdateConcurrencyException)
        {
            return OperationResult.Failure("This expense was changed elsewhere. Reload the page and try again.");
        }
    }

    public async Task<OperationResult> DeleteAsync(int userId, int expenseId)
    {
        var expense = await db.Expenses.SingleOrDefaultAsync(x => x.Id == expenseId && x.UserId == userId);
        if (expense is null)
            return OperationResult.Failure("Expense not found.");

        db.Expenses.Remove(expense);
        await db.SaveChangesAsync();
        return OperationResult.Success("Expense deleted.");
    }

    public Task<IReadOnlyList<SelectListItem>> GetActiveCategoryItemsAsync() =>
        GetCategoryItemsInternalAsync();

    private async Task<IReadOnlyList<SelectListItem>> GetCategoryItemsInternalAsync() =>
        await db.Categories.AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem(x.Name, x.Id.ToString()))
            .ToListAsync();

    private async Task<IReadOnlyList<SelectListItem>> GetAllCategoryItemsAsync() =>
        await db.Categories.AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem(x.Name, x.Id.ToString()))
            .ToListAsync();

    private static IReadOnlyList<SelectListItem> BuildPaymentItems() =>
        PaymentMethods.All.Select(x => new SelectListItem(x, x)).ToList();

    private async Task<OperationResult> ValidateBusinessRulesAsync(
        ExpenseFormViewModel model,
        int? existingCategoryId = null)
    {
        if (model.Amount <= 0 || model.Amount > AppConstants.MaximumMoney)
            return OperationResult.Failure("Enter a valid amount greater than zero.");
        if (string.IsNullOrWhiteSpace(model.Title))
            return OperationResult.Failure("Expense title is required.");
        if (model.ExpenseDate.Date > DateTime.Today.AddDays(1) ||
            model.ExpenseDate.Date < new DateTime(2000, 1, 1))
            return OperationResult.Failure("Enter a valid expense date.");
        if (!PaymentMethods.All.Contains(model.PaymentMethod))
            return OperationResult.Failure("Select a valid payment method.");

        var category = await db.Categories.AsNoTracking().SingleOrDefaultAsync(x => x.Id == model.CategoryId);
        if (category is null || (!category.IsActive && existingCategoryId != category.Id))
            return OperationResult.Failure("Select an active category.");

        return OperationResult.Success(string.Empty);
    }

    private static string? CleanOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
