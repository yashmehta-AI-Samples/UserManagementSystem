namespace UserManagement.Domain.Entities;

/// <summary>
/// Links a role to a permission it has been granted.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
public class RolePermission
{
    public string RoleId { get; set; } = string.Empty;

    public int PermissionId { get; set; }

    public Permission Permission { get; set; } = null!;
}
