using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserManagement.Infrastructure.Identity;

namespace UserManagement.Infrastructure.Persistence.Configurations;

/// <summary>
/// Column rules and indexes for users.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
internal sealed class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    /// <summary>
    /// Configures lengths, the unique email index and the active-status index.
    /// </summary>
    /// <param name="builder">Builder for the user entity.</param>
    /// <remarks>Created: 2026-12-15</remarks>
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(user => user.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(user => user.LastName).HasMaxLength(100).IsRequired();

        // Database-level guarantee against duplicate emails under concurrency (EX-03).
        builder.HasIndex(user => user.NormalizedEmail).IsUnique();

        // Fast dashboard counts and filtering (EX-06).
        builder.HasIndex(user => user.IsActive);
        builder.HasIndex(user => user.CreatedAtUtc);
    }
}
