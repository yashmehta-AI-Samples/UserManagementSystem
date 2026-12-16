using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserManagement.Domain.Entities;

namespace UserManagement.Infrastructure.Persistence.Configurations;

/// <summary>
/// Column rules for permissions.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
internal sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    /// <summary>
    /// Configures the permission name as required and unique.
    /// </summary>
    /// <param name="builder">Builder for the permission entity.</param>
    /// <remarks>Created: 2026-12-15</remarks>
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.Property(permission => permission.Name).HasMaxLength(100).IsRequired();
        builder.Property(permission => permission.Description).HasMaxLength(250);
        builder.HasIndex(permission => permission.Name).IsUnique();
    }
}
