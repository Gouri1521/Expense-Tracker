using ExpenseTracker.Data;
using ExpenseTracker.Helpers;
using ExpenseTracker.Interfaces;
using ExpenseTracker.Models;
using ExpenseTracker.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Services;

public class CategoryService(ApplicationDbContext db) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryListItemViewModel>> GetAllAsync() =>
        await db.Categories.AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new CategoryListItemViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                IsActive = x.IsActive,
                ExpenseCount = db.Expenses.Count(e => e.CategoryId == x.Id)
            })
            .ToListAsync();

    public async Task<CategoryFormViewModel?> GetForEditAsync(int id) =>
        await db.Categories.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new CategoryFormViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                IsActive = x.IsActive,
                Version = x.Version
            })
            .SingleOrDefaultAsync();

    public async Task<OperationResult> CreateAsync(CategoryFormViewModel model)
    {
        var normalized = NormalizeName(model.Name);
        if (await db.Categories.AnyAsync(x => x.NormalizedName == normalized))
            return OperationResult.Failure("A category with that name already exists.");

        db.Categories.Add(new Category
        {
            Name = model.Name.Trim(),
            NormalizedName = normalized,
            Description = CleanOptional(model.Description),
            IsActive = model.IsActive
        });

        try
        {
            await db.SaveChangesAsync();
            return OperationResult.Success("Category created.");
        }
        catch (DbUpdateException)
        {
            return OperationResult.Failure("A category with that name already exists.");
        }
    }

    public async Task<OperationResult> UpdateAsync(CategoryFormViewModel model)
    {
        var category = await db.Categories.SingleOrDefaultAsync(x => x.Id == model.Id);
        if (category is null)
            return OperationResult.Failure("Category not found.");
        if (category.Version != model.Version)
            return OperationResult.Failure("This category was changed elsewhere. Reload and try again.");

        var normalized = NormalizeName(model.Name);
        if (await db.Categories.AnyAsync(x => x.NormalizedName == normalized && x.Id != model.Id))
            return OperationResult.Failure("A category with that name already exists.");

        category.Name = model.Name.Trim();
        category.NormalizedName = normalized;
        category.Description = CleanOptional(model.Description);
        category.IsActive = model.IsActive;
        category.Version++;

        try
        {
            await db.SaveChangesAsync();
            return OperationResult.Success("Category updated.");
        }
        catch (DbUpdateConcurrencyException)
        {
            return OperationResult.Failure("This category was changed elsewhere. Reload and try again.");
        }
        catch (DbUpdateException)
        {
            return OperationResult.Failure("A category with that name already exists.");
        }
    }

    public async Task<OperationResult> ToggleActiveAsync(int id)
    {
        var category = await db.Categories.SingleOrDefaultAsync(x => x.Id == id);
        if (category is null)
            return OperationResult.Failure("Category not found.");

        category.IsActive = !category.IsActive;
        category.Version++;
        await db.SaveChangesAsync();
        return OperationResult.Success(category.IsActive ? "Category activated." : "Category deactivated.");
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var category = await db.Categories.SingleOrDefaultAsync(x => x.Id == id);
        if (category is null)
            return OperationResult.Failure("Category not found.");
        if (await db.Expenses.AnyAsync(x => x.CategoryId == id))
            return OperationResult.Failure("This category is used by expenses. Deactivate it instead.");

        db.Categories.Remove(category);
        await db.SaveChangesAsync();
        return OperationResult.Success("Category deleted.");
    }

    private static string NormalizeName(string name) => name.Trim().ToUpperInvariant();
    private static string? CleanOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
