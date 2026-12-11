using ExpenseTracker.Helpers;
using ExpenseTracker.Interfaces;
using ExpenseTracker.Models;
using ExpenseTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers;

[Authorize(Roles = AppRoles.User)]
public class ExpensesController(IExpenseService expenseService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] ExpenseFilterViewModel filter)
    {
        if (!ModelState.IsValid)
        {
            filter = new ExpenseFilterViewModel();
            TempData["Error"] = "Some filters were invalid and have been reset.";
        }
        return View(await expenseService.GetListAsync(User.GetUserId(), filter));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var model = await expenseService.GetDetailsAsync(User.GetUserId(), id);
        return model is null ? NotFound() : View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new ExpenseFormViewModel();
        await expenseService.PopulateChoicesAsync(model);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ExpenseFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await expenseService.PopulateChoicesAsync(model);
            return View(model);
        }

        var result = await expenseService.CreateAsync(User.GetUserId(), model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            await expenseService.PopulateChoicesAsync(model);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = result.Value });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await expenseService.GetForEditAsync(User.GetUserId(), id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(ExpenseFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await expenseService.PopulateChoicesAsync(model, true);
            return View(model);
        }

        var result = await expenseService.UpdateAsync(User.GetUserId(), model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            await expenseService.PopulateChoicesAsync(model, true);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await expenseService.DeleteAsync(User.GetUserId(), id);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return result.Succeeded ? RedirectToAction(nameof(Index)) : NotFound();
    }
}
