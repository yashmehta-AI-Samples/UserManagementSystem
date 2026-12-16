using Microsoft.Extensions.DependencyInjection;

namespace UserManagement.Infrastructure.Seeding;

/// <summary>
/// Runs the database seeder at application start.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
public static class SeedingExtensions
{
    /// <summary>
    /// Creates a scope and seeds roles and the administrator.
    /// </summary>
    /// <param name="services">The application's root service provider.</param>
    /// <returns>A task that completes when seeding has finished.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    public static async Task SeedDatabaseAsync(this IServiceProvider services)
    {
        await using AsyncServiceScope scope = services.CreateAsyncScope();
        DatabaseSeeder seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
        await seeder.SeedAsync();
    }
}
