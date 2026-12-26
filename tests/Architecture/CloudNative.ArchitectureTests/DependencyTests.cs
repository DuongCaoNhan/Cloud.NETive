using System.Reflection;
using NetArchTest.Rules;

namespace CloudNative.ArchitectureTests;

/// <summary>Layer rules (ADR-001), checked against the compiled service assemblies this project references.</summary>
public class DependencyTests
{
    [Theory]
    [InlineData("CloudNative.FinanceService")]
    [InlineData("CloudNative.AIService")]
    [InlineData("CloudNative.InventoryService")]
    public void Domain_MustNot_DependOnOuterLayers(string service) =>
        AssertNoDependency(
            Types.InAssembly(Assembly.Load($"{service}.Domain")),
            $"{service}.Application", $"{service}.Infrastructure", $"{service}.API",
            "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore", "MediatR");

    [Theory]
    [InlineData("CloudNative.FinanceService")]
    [InlineData("CloudNative.AIService")]
    [InlineData("CloudNative.InventoryService")]
    public void Application_MustNot_DependOnInfrastructure(string service) =>
        AssertNoDependency(
            Types.InAssembly(Assembly.Load($"{service}.Application")),
            $"{service}.Infrastructure", $"{service}.API", "Microsoft.EntityFrameworkCore");

    [Fact]
    public void FinanceControllers_MustNot_BypassMediatR()
    {
        var types = Types.InAssembly(Assembly.Load("CloudNative.FinanceService.API"));
        var controllers = types.That().ResideInNamespace("CloudNative.FinanceService.API.Controllers");
        Assert.NotEmpty(controllers.GetTypes());

        var result = controllers.ShouldNot()
            .HaveDependencyOnAny("CloudNative.FinanceService.Infrastructure", "CloudNative.FinanceService.Domain")
            .GetResult();
        Assert.True(result.IsSuccessful, $"Controllers must only use IMediator: {Names(result)}");
    }

    private static void AssertNoDependency(Types types, params string[] forbidden)
    {
        var result = types.ShouldNot().HaveDependencyOnAny(forbidden).GetResult();
        Assert.True(result.IsSuccessful, $"Must not depend on any of [{string.Join(", ", forbidden)}]: {Names(result)}");
    }

    private static string Names(TestResult result) => string.Join(", ", result.FailingTypeNames ?? []);
}
