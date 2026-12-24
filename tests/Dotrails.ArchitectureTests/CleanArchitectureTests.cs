using System.Reflection;
using NetArchTest.Rules;
using Xunit;

namespace Dotrails.ArchitectureTests;

public sealed class CleanArchitectureTests
{
    private static readonly ServiceAssemblies[] AllServices =
    [
        new(
            "Identity",
            typeof(Identity.Domain.AssemblyReference).Assembly,
            typeof(Identity.Application.DependencyInjection).Assembly,
            typeof(Identity.Infrastructure.DependencyInjection).Assembly,
            typeof(Identity.Api.Endpoints.PingEndpoint).Assembly),
        new(
            "NetworkOps",
            typeof(NetworkOps.Domain.AssemblyReference).Assembly,
            typeof(NetworkOps.Application.DependencyInjection).Assembly,
            typeof(NetworkOps.Infrastructure.DependencyInjection).Assembly,
            typeof(NetworkOps.Api.Endpoints.PingEndpoint).Assembly),
        new(
            "Commercial",
            typeof(Commercial.Domain.AssemblyReference).Assembly,
            typeof(Commercial.Application.DependencyInjection).Assembly,
            typeof(Commercial.Infrastructure.DependencyInjection).Assembly,
            typeof(Commercial.Api.Endpoints.PingEndpoint).Assembly),
        new(
            "Comms",
            typeof(Comms.Domain.AssemblyReference).Assembly,
            typeof(Comms.Application.DependencyInjection).Assembly,
            typeof(Comms.Infrastructure.DependencyInjection).Assembly,
            typeof(Comms.Api.Endpoints.PingEndpoint).Assembly)
    ];

    public static TheoryData<string> ServiceNames()
    {
        var data = new TheoryData<string>();
        foreach (var service in AllServices)
        {
            data.Add(service.Name);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(ServiceNames))]
    public void Domain_Should_Not_Depend_On_Outer_Layers_Or_Infrastructure(string serviceName)
    {
        var service = AllServices.Single(s => s.Name == serviceName);

        var result = Types.InAssembly(service.Domain)
            .ShouldNot()
            .HaveDependencyOnAny(
                service.Application.GetName().Name!,
                service.Infrastructure.GetName().Name!,
                service.Api.GetName().Name!,
                "Microsoft.EntityFrameworkCore",
                "MassTransit",
                "Dapper")
            .GetResult();

        Assert.True(result.IsSuccessful, $"Domain layer violation in {serviceName}: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Theory]
    [MemberData(nameof(ServiceNames))]
    public void Application_Should_Not_Depend_On_Infrastructure_Or_Api(string serviceName)
    {
        var service = AllServices.Single(s => s.Name == serviceName);

        var result = Types.InAssembly(service.Application)
            .ShouldNot()
            .HaveDependencyOnAny(
                service.Infrastructure.GetName().Name!,
                service.Api.GetName().Name!,
                "Microsoft.EntityFrameworkCore",
                "Npgsql")
            .GetResult();

        Assert.True(result.IsSuccessful, $"Application layer violation in {serviceName}: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Theory]
    [MemberData(nameof(ServiceNames))]
    public void Microservice_Should_Not_Reference_Other_Microservices(string serviceName)
    {
        var service = AllServices.Single(s => s.Name == serviceName);
        var forbiddenPrefixes = AllServices
            .Where(other => other.Name != serviceName)
            .Select(other => $"Dotrails.{other.Name}")
            .ToArray();

        Assembly[] serviceAssemblies = [service.Domain, service.Application, service.Infrastructure, service.Api];

        foreach (var assembly in serviceAssemblies)
        {
            var result = Types.InAssembly(assembly)
                .ShouldNot()
                .HaveDependencyOnAny(forbiddenPrefixes)
                .GetResult();

            Assert.True(
                result.IsSuccessful,
                $"Cross-microservice coupling detected in {assembly.GetName().Name}: {string.Join(", ", result.FailingTypeNames ?? [])}");
        }
    }

    private sealed record ServiceAssemblies(
        string Name,
        Assembly Domain,
        Assembly Application,
        Assembly Infrastructure,
        Assembly Api);
}
