namespace UserManagement.Infrastructure.Seeding;

/// <summary>
/// Initial administrator account, read from User Secrets or environment variables.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
public sealed class SeedOptions
{
    public const string SectionName = "Seed";

    public string AdminEmail { get; set; } = string.Empty;

    public string AdminPassword { get; set; } = string.Empty;
}
