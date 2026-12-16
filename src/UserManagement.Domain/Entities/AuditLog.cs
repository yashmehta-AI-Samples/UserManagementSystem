namespace UserManagement.Domain.Entities;

/// <summary>
/// Records who created, modified or deactivated a record and when.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
public class AuditLog
{
    public long Id { get; set; }

    public string Action { get; set; } = string.Empty;

    public string EntityName { get; set; } = string.Empty;

    public string EntityId { get; set; } = string.Empty;

    public string PerformedBy { get; set; } = string.Empty;

    public DateTime PerformedAtUtc { get; set; }

    public string? Details { get; set; }
}
