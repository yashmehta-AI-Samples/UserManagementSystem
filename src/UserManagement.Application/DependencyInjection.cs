using Microsoft.Extensions.DependencyInjection;

namespace UserManagement.Application;

/// <summary>
/// Registers the services of the Application layer.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
public static class DependencyInjection
{
    /// <summary>
    /// Adds Application-layer services such as use cases and validators.
    /// </summary>
    /// <param name="services">The service collection to extend.</param>
    /// <returns>The same service collection for chaining.</returns>
    /// <remarks>Created: 2026-12-15</remarks>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Feature services (UserService, RoleService, ...) are registered here from Day 5.
        return services;
    }
}
