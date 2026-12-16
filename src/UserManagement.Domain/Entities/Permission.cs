namespace UserManagement.Domain.Entities;

/// <summary>
/// A named permission, such as "Users.Create", that can be granted to roles.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
public class Permission
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
