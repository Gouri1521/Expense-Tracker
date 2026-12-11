using ExpenseTracker.Interfaces;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class AdminDashboardController(IDashboardService dashboardService) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await dashboardService.GetAdminDashboardAsync());
}
