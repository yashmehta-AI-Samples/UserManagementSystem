using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UserManagement.Domain.Entities;
using UserManagement.Infrastructure.Identity;

namespace UserManagement.Infrastructure.Persistence;

/// <summary>
/// EF Core context holding Identity tables plus permissions and audit logs.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Permission> Permissions => Set<Permission>();

    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    /// <summary>
    /// Applies Identity mappings and every entity configuration in this assembly.
    /// </summary>
    /// <param name="builder">The model builder.</param>
    /// <remarks>Created: 2026-12-15</remarks>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
