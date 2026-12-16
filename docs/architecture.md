# Architecture - User Management System

Last updated: 2026-12-15

## 1. Overview

ASP.NET Core 10 MVC with Razor Views, AdminLTE 4, SQL Server, Entity Framework Core,
ASP.NET Core Identity, Serilog, xUnit and GitHub Actions.

## 2. Layers and dependency direction

```
Web  ->  Application  <-  Infrastructure
            |
            v
          Domain
```

- Domain depends on nothing.
- Application depends on Domain only and defines interfaces (for example `ISignInService`).
- Infrastructure implements those interfaces with EF Core and Identity.
- Web depends on Application (interfaces) and Infrastructure (registration only).
- Composition root: `Program.cs` calls `AddApplication()` and `AddInfrastructure()`.

## 3. Where code goes

| Layer | Contains | Must not contain |
| --- | --- | --- |
| Web | Controllers, views, view models, filters | Business rules, DbContext calls |
| Application | Interfaces, DTOs, use-case services, validation | EF Core, Identity, HTTP types |
| Domain | Entities, business rules | Framework references |
| Infrastructure | DbContext, migrations, Identity, implementations of Application interfaces | UI code |

## 4. Architecture decision records

Each ADR: Context, Decision, Consequences, Status.

### ADR-001 Layered architecture
- Context: three developers build separate features in parallel on one repository.
- Decision: Web, Application, Domain and Infrastructure projects with one-way references.
- Consequences: clear ownership and testable layers; slightly more projects to maintain.
- Status: Accepted, 2026-12-15.

### ADR-002 No generic repository over EF Core
- Context: a repository layer is often added by habit.
- Decision: use `DbContext` (unit of work) and `DbSet` (repository) directly inside Infrastructure services.
- Consequences: less code, full LINQ and EF features; Application stays independent through its own interfaces.
- Status: Accepted, 2026-12-15.

### ADR-003 ApplicationUser lives in Infrastructure
- Context: `ApplicationUser` inherits from Identity's `IdentityUser`.
- Decision: keep it in Infrastructure so Domain has no framework dependency.
- Consequences: Web and Application work with DTOs and interfaces, not Identity types.
- Status: Accepted, 2026-12-15.

### ADR-004 Global AuthorizeFilter
- Context: a forgotten `[Authorize]` attribute would expose a page.
- Decision: every controller action requires a signed-in user; public actions opt out with `[AllowAnonymous]`.
- Consequences: secure by default; login, access-denied and error pages are explicitly anonymous.
- Status: Accepted, 2026-12-15.

### ADR-005 Optimistic concurrency with Identity ConcurrencyStamp
- Context: two administrators may update the same user (EX-02).
- Decision: rely on Identity's `ConcurrencyStamp`; `UserManager.UpdateAsync` returns `ConcurrencyFailure`.
- Consequences: no extra rowversion column; the UI must show a "changed by another user" message.
- Status: Accepted, 2026-12-15.

### ADR-006 Secrets only in User Secrets and environment variables
- Context: credentials must never be committed.
- Decision: no connection string in appsettings files; User Secrets locally, environment variables or a vault on servers.
- Consequences: each developer configures their own secrets; GitHub push protection is enabled.
- Status: Accepted, 2026-12-15.

### ADR-007 SQLite in-memory for integration tests
- Context: GitHub Actions runners have no SQL Server.
- Decision: integration tests replace SQL Server with in-memory SQLite through `WebApplicationFactory`.
- Consequences: fast, isolated tests; SQL Server-specific behaviour is verified manually or with a container later.
- Status: Accepted, 2026-12-15.

### ADR-008 Migration rules for parallel development
- One migration per feature branch with a descriptive name.
- Never edit a migration already merged to master.
- When two branches add migrations, the later one rebases, deletes its unmerged migration and regenerates it.
- Schema changes only through `dotnet ef`; no manual edits to shared databases.
- Status: Accepted, 2026-12-15.

### ADR-009 Test projects exempt from documentation analyzers
- Context: xUnit test names describe behaviour already.
- Decision: custom documentation and creation-date analyzers apply to `src` projects only.
- Status: Accepted, 2026-12-15.

## 5. Scaling notes (50,000 concurrent requests)

- Stateless web servers behind a load balancer; shared Data Protection keys for cookies.
- Async I/O everywhere; `AsNoTracking`, projection to DTOs and server-side paging on reads.
- Indexes on filtered and sorted columns; SQL connection pooling.
- Cache read-mostly data such as permissions per role.

## 6. How Claude is kept inside this architecture

- `CLAUDE.md` and `instruction.md` state these layer rules.
- `architecture-review` skill and read-only architect subagent check every change.
- Hooks block edits to policy files; analyzers and CI enforce coding rules.
- Automatic Claude PR review plus mandatory human approval before merge.
