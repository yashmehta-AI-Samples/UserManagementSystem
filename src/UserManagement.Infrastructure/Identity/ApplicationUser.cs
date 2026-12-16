using Microsoft.AspNetCore.Identity;

namespace UserManagement.Infrastructure.Identity;

/// <summary>
/// Identity user extended with profile and status fields.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; }
}
