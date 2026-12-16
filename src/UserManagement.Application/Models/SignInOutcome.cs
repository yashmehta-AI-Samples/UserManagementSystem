namespace UserManagement.Application.Models;

/// <summary>
/// Possible results of a sign-in attempt.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
public enum SignInOutcome
{
    Succeeded,
    InvalidCredentials,
    LockedOut,
    Inactive
}
