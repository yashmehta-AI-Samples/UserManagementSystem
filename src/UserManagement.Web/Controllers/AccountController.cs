using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Models;
using UserManagement.Web.Models;

namespace UserManagement.Web.Controllers;

/// <summary>
/// Handles login, logout and access-denied pages.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
public class AccountController(ISignInService signInService) : Controller
{
    /// <summary>
    /// Shows the login form.
    /// </summary>
    /// <param name="returnUrl">Page to return to after a successful login.</param>
    /// <returns>The login view.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    /// <summary>
    /// Validates the posted credentials and signs the user in.
    /// </summary>
    /// <param name="model">Posted login values.</param>
    /// <param name="returnUrl">Page to return to after a successful login.</param>
    /// <param name="cancellationToken">Token used to cancel the request.</param>
    /// <returns>A redirect on success, otherwise the login view with errors.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginViewModel model,
        string? returnUrl,
        CancellationToken cancellationToken)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        SignInOutcome outcome = await signInService.SignInAsync(
            model.Email,
            model.Password,
            model.RememberMe,
            cancellationToken);

        if (outcome == SignInOutcome.Succeeded)
        {
            return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "/");
        }

        // Same message for unknown, inactive and wrong-password users, so accounts cannot be guessed.
        string message = outcome == SignInOutcome.LockedOut
            ? "Account locked after too many attempts. Try again later."
            : "Invalid login attempt.";
        ModelState.AddModelError(string.Empty, message);
        return View(model);
    }

    /// <summary>
    /// Signs the current user out.
    /// </summary>
    /// <returns>A redirect to the login page.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInService.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    /// <summary>
    /// Shows the page for users without the required permission.
    /// </summary>
    /// <returns>The access-denied view.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
