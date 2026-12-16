# Database Design - User Management System

Last updated: 2026-12-15

Database: SQL Server (LocalDB in development). Schema managed only by EF Core migrations
in `src/UserManagement.Infrastructure/Persistence/Migrations`.

## Tables

| Table | Purpose | Key columns |
| --- | --- | --- |
| AspNetUsers | Users (Identity) plus FirstName, LastName, IsActive, CreatedAtUtc | Id (string, PK) |
| AspNetRoles | Roles such as Admin and User | Id (string, PK) |
| AspNetUserRoles | Users assigned to roles | UserId + RoleId (PK) |
| AspNetUserClaims, AspNetRoleClaims, AspNetUserLogins, AspNetUserTokens | Identity support tables | Id / composite |
| Permissions | Named permissions, for example Users.Create | Id (int, PK), Name (unique) |
| RolePermissions | Permissions granted to roles | RoleId + PermissionId (PK) |
| AuditLogs | Who created, modified or deactivated what, and when | Id (bigint, PK) |

## Relationships

- RolePermissions.RoleId -> AspNetRoles.Id (cascade delete)
- RolePermissions.PermissionId -> Permissions.Id (cascade delete)
- AspNetUserRoles links AspNetUsers and AspNetRoles (Identity default)

## Indexes

| Table | Index | Reason |
| --- | --- | --- |
| AspNetUsers | NormalizedEmail (unique) | No duplicate emails, even under concurrent requests (EX-03) |
| AspNetUsers | IsActive | Dashboard counts and filtering (EX-06, EX-14) |
| AspNetUsers | CreatedAtUtc | Recently created users |
| Permissions | Name (unique) | One definition per permission |
| AuditLogs | PerformedAtUtc | Date-range filters |
| AuditLogs | EntityName + EntityId | History of one record |

## Concurrency

Users and roles use Identity's `ConcurrencyStamp`. A save with an outdated stamp fails with
`ConcurrencyFailure` and the user is asked to reload (EX-02).

## Migration history

| Migration | Date | Author | Purpose |
| --- | --- | --- | --- |
| InitialCreate | 2026-12-15 | Developer 1 | Identity tables, Permissions, RolePermissions, AuditLogs, indexes |
