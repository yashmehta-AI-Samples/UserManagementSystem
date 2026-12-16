using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using UserManagement.Infrastructure.Identity;

namespace UserManagement.Infrastructure.Seeding;

/// <summary>
/// Creates the default roles and the first administrator when they do not exist.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
public sealed class DatabaseSeeder(
    RoleManager<IdentityRole> roleManager,
    UserManager<ApplicationUser> userManager,
    IOptions<SeedOptions> seedOptions,
    ILogger<DatabaseSeeder> logger)
{
    public const string AdminRole = "Admin";
    public const string UserRole = "User";

    /// <summary>
    /// Seeds roles and the administrator account.
    /// </summary>
    /// <returns>A task that completes when seeding has finished.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    public async Task SeedAsync()
    {
        await EnsureRoleAsync(AdminRole);
        await EnsureRoleAsync(UserRole);
        await EnsureAdministratorAsync();
    }

    /// <summary>
    /// Creates a role when it is missing.
    /// </summary>
    /// <param name="roleName">Name of the role.</param>
    /// <returns>A task that completes when the role exists.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    private async Task EnsureRoleAsync(string roleName)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    /// <summary>
    /// Creates the administrator from configuration when no such user exists.
    /// </summary>
    /// <returns>A task that completes when the administrator exists or was skipped.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    private async Task EnsureAdministratorAsync()
    {
        SeedOptions options = seedOptions.Value;
        if (string.IsNullOrWhiteSpace(options.AdminEmail)
            || string.IsNullOrWhiteSpace(options.AdminPassword))
        {
            logger.LogWarning("Seed admin email or password is not configured. Skipping.");
            return;
        }

        if (await userManager.FindByEmailAsync(options.AdminEmail) is not null)
        {
            return;
        }

        ApplicationUser administrator = CreateAdministrator(options.AdminEmail);
        IdentityResult result = await userManager.CreateAsync(administrator, options.AdminPassword);
        if (!result.Succeeded)
        {
            string errors = string.Join(", ", result.Errors.Select(error => error.Description));
            logger.LogError("Administrator seeding failed: {Errors}", errors);
            return;
        }

        await userManager.AddToRoleAsync(administrator, AdminRole);
        logger.LogInformation("Administrator account seeded.");
    }

    /// <summary>
    /// Builds the administrator user entity.
    /// </summary>
    /// <param name="email">Administrator email address.</param>
    /// <returns>A new, active administrator user.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    private static ApplicationUser CreateAdministrator(string email)
    {
        return new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FirstName = "System",
            LastName = "Administrator",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}
