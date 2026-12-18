using System.Reflection;
using NetArchTest.Rules;
using Shouldly;

namespace UserManagement.UnitTests.Architecture;

/// <summary>
/// Enforces the layer rules from docs/architecture.md (ADR-001, ADR-003) on every build.
/// A failing test lists the types that break the rule.
/// </summary>
public class ArchitectureTests
{
    private const string DomainNamespace = "UserManagement.Domain";
    private const string ApplicationNamespace = "UserManagement.Application";
    private const string InfrastructureNamespace = "UserManagement.Infrastructure";
    private const string WebNamespace = "UserManagement.Web";

    private static readonly Assembly DomainAssembly =
        typeof(UserManagement.Domain.Entities.AuditLog).Assembly;

    private static readonly Assembly ApplicationAssembly =
        typeof(UserManagement.Application.DependencyInjection).Assembly;

    private static readonly Assembly InfrastructureAssembly =
        typeof(UserManagement.Infrastructure.DependencyInjection).Assembly;

    private static readonly Assembly WebAssembly = typeof(Program).Assembly;

    [Fact]
    public void Domain_ShouldNotDependOnOtherLayersOrFrameworks()
    {
        TestResult result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                ApplicationNamespace,
                InfrastructureNamespace,
                WebNamespace,
                "Microsoft.EntityFrameworkCore",
                "Microsoft.AspNetCore")
            .GetResult();

        AssertSuccessful(result);
    }

    [Fact]
    public void Application_ShouldNotDependOnInfrastructureWebOrDataAccess()
    {
        TestResult result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                InfrastructureNamespace,
                WebNamespace,
                "Microsoft.EntityFrameworkCore",
                "Microsoft.AspNetCore.Identity")
            .GetResult();

        AssertSuccessful(result);
    }

    [Fact]
    public void Infrastructure_ShouldNotDependOnWeb()
    {
        TestResult result = Types.InAssembly(InfrastructureAssembly)
            .ShouldNot()
            .HaveDependencyOn(WebNamespace)
            .GetResult();

        AssertSuccessful(result);
    }

    [Fact]
    public void Controllers_ShouldNotUseDbContextOrIdentityDirectly()
    {
        TestResult result = Types.InAssembly(WebAssembly)
            .That()
            .HaveNameEndingWith("Controller")
            .ShouldNot()
            .HaveDependencyOnAny(
                "Microsoft.EntityFrameworkCore",
                "Microsoft.AspNetCore.Identity",
                $"{InfrastructureNamespace}.Persistence",
                $"{InfrastructureNamespace}.Identity")
            .GetResult();

        AssertSuccessful(result);
    }

    private static void AssertSuccessful(TestResult result)
    {
        IEnumerable<string> failingTypes = result.FailingTypeNames ?? Enumerable.Empty<string>();
        result.IsSuccessful.ShouldBeTrue(
            "Architecture rule broken by: " + string.Join(", ", failingTypes));
    }
}
