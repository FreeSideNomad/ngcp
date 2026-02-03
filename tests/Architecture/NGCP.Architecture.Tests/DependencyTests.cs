using System.Reflection;
using NetArchTest.Rules;

namespace NGCP.Architecture.Tests;

/// <summary>
/// Architecture tests to enforce dependency rules between layers.
/// </summary>
public class DependencyTests
{
    private static readonly Assembly DomainAssembly = typeof(AccountServicing.Domain.Primitives.Money).Assembly;
    private static readonly Assembly ContractsAssembly = typeof(AccountServicing.Contracts.Events.AccountCreatedEvent).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(AccountServicing.Infrastructure.Persistence.MartenAccountRepository).Assembly;

    [Fact]
    public void DomainShouldNotReferenceInfrastructure()
    {
        var result = Types.InAssembly(DomainAssembly)
            .Should()
            .NotHaveDependencyOn("AccountServicing.Infrastructure")
            .GetResult();

        Assert.True(result.IsSuccessful, GetFailingTypes(result));
    }

    [Fact]
    public void DomainShouldNotReferenceApplication()
    {
        var result = Types.InAssembly(DomainAssembly)
            .Should()
            .NotHaveDependencyOn("AccountServicing.Application")
            .GetResult();

        Assert.True(result.IsSuccessful, GetFailingTypes(result));
    }

    [Fact]
    public void DomainShouldNotReferenceHostProjects()
    {
        var result = Types.InAssembly(DomainAssembly)
            .Should()
            .NotHaveDependencyOnAny(
                "NGCP.Api",
                "NGCP.Worker",
                "NGCP.Web",
                "NGCP.Host")
            .GetResult();

        Assert.True(result.IsSuccessful, GetFailingTypes(result));
    }

    [Fact]
    public void ContractsShouldNotReferenceInfrastructure()
    {
        var result = Types.InAssembly(ContractsAssembly)
            .Should()
            .NotHaveDependencyOn("AccountServicing.Infrastructure")
            .GetResult();

        Assert.True(result.IsSuccessful, GetFailingTypes(result));
    }

    [Fact]
    public void ContractsShouldNotReferenceApplication()
    {
        var result = Types.InAssembly(ContractsAssembly)
            .Should()
            .NotHaveDependencyOn("AccountServicing.Application")
            .GetResult();

        Assert.True(result.IsSuccessful, GetFailingTypes(result));
    }

    [Fact]
    public void ContractsShouldNotReferenceDomain()
    {
        // Contracts should only depend on SharedKernel, not Domain
        var result = Types.InAssembly(ContractsAssembly)
            .Should()
            .NotHaveDependencyOn("AccountServicing.Domain")
            .GetResult();

        Assert.True(result.IsSuccessful, GetFailingTypes(result));
    }

    [Fact]
    public void InfrastructureShouldNotReferenceApi()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .Should()
            .NotHaveDependencyOn("NGCP.Api")
            .GetResult();

        Assert.True(result.IsSuccessful, GetFailingTypes(result));
    }

    [Fact]
    public void InfrastructureShouldNotReferenceHostProjects()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .Should()
            .NotHaveDependencyOnAny(
                "NGCP.Api",
                "NGCP.Worker",
                "NGCP.Web",
                "NGCP.Host")
            .GetResult();

        Assert.True(result.IsSuccessful, GetFailingTypes(result));
    }

    private static string GetFailingTypes(TestResult result)
    {
        if (result.FailingTypeNames == null || !result.FailingTypeNames.Any())
            return string.Empty;
        return $"Failing types: {string.Join(", ", result.FailingTypeNames)}";
    }
}
