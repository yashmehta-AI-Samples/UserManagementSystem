using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UserManagement.Application.Interfaces;
using UserManagement.Infrastructure.Identity;
using UserManagement.Infrastructure.Persistence;
using UserManagement.Infrastructure.Seeding;

namespace UserManagement.Infrastructure;

/// <summary>
/// Registers EF Core, ASP.NET Core Identity and other Infrastructure services.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
public static class DependencyInjection
{
    /// <summary>
    /// Adds the database context, Identity and Infrastructure implementations of Application interfaces.
    /// </summary>
    /// <param name="services">The service collection to extend.</param>
    /// <param name="configuration">Application configuration holding the connection string.</param>
    /// <returns>The same service collection for chaining.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(ConfigureDatabase);

        services
            .AddIdentity<ApplicationUser, IdentityRole>(ConfigureIdentityOptions)
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        // Re-validate the security stamp every minute so deactivated users are signed out (EX-04).
        services.Configure<SecurityStampValidatorOptions>(
            options => options.ValidationInterval = TimeSpan.FromMinutes(1));

        services.Configure<SeedOptions>(configuration.GetSection(SeedOptions.SectionName));
        services.AddScoped<ISignInService, SignInService>();
        services.AddScoped<DatabaseSeeder>();

        return services;
    }

    /// <summary>
    /// Configures SQL Server using the connection string read when the context is first created.
    /// </summary>
    /// <param name="serviceProvider">Provider used to read configuration.</param>
    /// <param name="options">Options builder for the database context.</param>
    /// <remarks>Created: 2026-12-15</remarks>
    private static void ConfigureDatabase(
        IServiceProvider serviceProvider,
        DbContextOptionsBuilder options)
    {
        IConfiguration configuration = serviceProvider.GetRequiredService<IConfiguration>();
        string? connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured. Set it with dotnet user-secrets.");
        }

        options.UseSqlServer(connectionString);
    }

    /// <summary>
    /// Applies the password, lockout and user rules for ASP.NET Core Identity.
    /// </summary>
    /// <param name="options">Identity options to configure.</param>
    /// <remarks>Created: 2026-12-15</remarks>
    private static void ConfigureIdentityOptions(IdentityOptions options)
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    }
}
