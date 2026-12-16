using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Web.Models;

namespace UserManagement.Web.Controllers;

/// <summary>
/// Dashboard and error pages.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
public class HomeController : Controller
{
    /// <summary>
    /// Shows the dashboard.
    /// </summary>
    /// <returns>The dashboard view.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    public IActionResult Index()
    {
        return View();
    }

    /// <summary>
    /// Shows a friendly error page with the request identifier only.
    /// </summary>
    /// <returns>The error view.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        string requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        return View(new ErrorViewModel { RequestId = requestId });
    }
}
