using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserManagement.Domain.Entities;

namespace UserManagement.Infrastructure.Persistence.Configurations;

/// <summary>
/// Column rules and indexes for audit logs.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
internal sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    /// <summary>
    /// Configures lengths and the indexes used by audit log filters.
    /// </summary>
    /// <param name="builder">Builder for the audit log entity.</param>
    /// <remarks>Created: 2026-12-15</remarks>
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.Property(log => log.Action).HasMaxLength(50).IsRequired();
        builder.Property(log => log.EntityName).HasMaxLength(100).IsRequired();
        builder.Property(log => log.EntityId).HasMaxLength(450).IsRequired();
        builder.Property(log => log.PerformedBy).HasMaxLength(256).IsRequired();
        builder.Property(log => log.Details).HasMaxLength(2000);

        builder.HasIndex(log => log.PerformedAtUtc);
        builder.HasIndex(log => new { log.EntityName, log.EntityId });
    }
}
