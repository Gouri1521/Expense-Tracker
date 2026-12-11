using ExpenseTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers;

public class HomeController : Controller
{
    [AllowAnonymous]
    public IActionResult Index()
    {
        if (!(User.Identity?.IsAuthenticated ?? false))
            return RedirectToAction("Login", "Account");

        return User.IsInRole(AppRoles.Admin)
            ? RedirectToAction("Index", "AdminDashboard")
            : RedirectToAction("Index", "Dashboard");
    }
}
