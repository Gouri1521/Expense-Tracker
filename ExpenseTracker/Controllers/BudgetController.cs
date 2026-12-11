using ExpenseTracker.Helpers;
using ExpenseTracker.Interfaces;
using ExpenseTracker.Models;
using ExpenseTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers;

[Authorize(Roles = AppRoles.User)]
public class BudgetController(IBudgetService budgetService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int? editId = null)
    {
        var model = await budgetService.GetPageAsync(User.GetUserId());
        if (editId.HasValue)
        {
            var selected = model.Budgets.SingleOrDefault(x => x.Id == editId.Value);
            if (selected is null)
                return NotFound();

            model.Form = new BudgetFormViewModel
            {
                Id = selected.Id,
                Month = selected.Month,
                Year = selected.Year,
                Amount = selected.Amount,
                Version = selected.Version
            };
        }
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Save(BudgetFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            var page = await budgetService.GetPageAsync(User.GetUserId());
            page.Form = form;
            return View(nameof(Index), page);
        }

        var result = await budgetService.SaveAsync(User.GetUserId(), form);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            var page = await budgetService.GetPageAsync(User.GetUserId());
            page.Form = form;
            return View(nameof(Index), page);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await budgetService.DeleteAsync(User.GetUserId(), id);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return result.Succeeded ? RedirectToAction(nameof(Index)) : NotFound();
    }
}
