using ExpenseTracker.Helpers;
using ExpenseTracker.Interfaces;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers;

[Authorize(Roles = AppRoles.User)]
public class DashboardController(IDashboardService dashboardService) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await dashboardService.GetUserDashboardAsync(User.GetUserId()));
}
