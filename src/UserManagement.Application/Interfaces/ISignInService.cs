using UserManagement.Application.Models;

namespace UserManagement.Application.Interfaces;

/// <summary>
/// Signs users in and out without exposing ASP.NET Core Identity types to the Web layer.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
public interface ISignInService
{
    /// <summary>
    /// Validates the credentials and creates the authentication cookie.
    /// </summary>
    /// <param name="email">Email address entered by the user.</param>
    /// <param name="password">Password entered by the user.</param>
    /// <param name="rememberMe">Whether the cookie should persist across browser sessions.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>The outcome of the sign-in attempt.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    Task<SignInOutcome> SignInAsync(
        string email,
        string password,
        bool rememberMe,
        CancellationToken cancellationToken);

    /// <summary>
    /// Removes the authentication cookie of the current user.
    /// </summary>
    /// <returns>A task that completes when the user is signed out.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    Task SignOutAsync();
}
