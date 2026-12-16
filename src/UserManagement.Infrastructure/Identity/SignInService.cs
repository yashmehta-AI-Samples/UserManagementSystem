using Microsoft.AspNetCore.Identity;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Models;

namespace UserManagement.Infrastructure.Identity;

/// <summary>
/// Implements sign-in and sign-out with ASP.NET Core Identity and blocks inactive users.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
internal sealed class SignInService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager) : ISignInService
{
    /// <summary>
    /// Checks the user's status and password, then creates the authentication cookie.
    /// </summary>
    /// <param name="email">Email address entered by the user.</param>
    /// <param name="password">Password entered by the user.</param>
    /// <param name="rememberMe">Whether the cookie should persist across browser sessions.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>The outcome of the sign-in attempt.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    public async Task<SignInOutcome> SignInAsync(
        string email,
        string password,
        bool rememberMe,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        ApplicationUser? user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return SignInOutcome.InvalidCredentials;
        }

        if (!user.IsActive)
        {
            return SignInOutcome.Inactive;
        }

        SignInResult result = await signInManager.PasswordSignInAsync(
            user,
            password,
            rememberMe,
            lockoutOnFailure: true);

        return MapResult(result);
    }

    /// <summary>
    /// Removes the authentication cookie of the current user.
    /// </summary>
    /// <returns>A task that completes when the user is signed out.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    public Task SignOutAsync()
    {
        return signInManager.SignOutAsync();
    }

    /// <summary>
    /// Converts an Identity sign-in result into the Application-layer outcome.
    /// </summary>
    /// <param name="result">Result returned by the sign-in manager.</param>
    /// <returns>The matching sign-in outcome.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    private static SignInOutcome MapResult(SignInResult result)
    {
        if (result.Succeeded)
        {
            return SignInOutcome.Succeeded;
        }

        return result.IsLockedOut ? SignInOutcome.LockedOut : SignInOutcome.InvalidCredentials;
    }
}
