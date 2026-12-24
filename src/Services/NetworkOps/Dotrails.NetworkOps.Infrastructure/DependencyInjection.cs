using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.BuildingBlocks.Infrastructure.Auth;
using Dotrails.BuildingBlocks.Infrastructure.Messaging;
using Dotrails.BuildingBlocks.Infrastructure.Persistence;
using Dotrails.NetworkOps.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Dotrails.NetworkOps.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddNetworkOpsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("dotrails-networkops")
            ?? "Host=localhost;Database=dotrails_networkops;Username=postgres;Password=postgres";

        services.AddDbContext<NetworkOpsDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<NetworkOpsDbContext>());
        services.AddSingleton<IDbConnectionFactory>(_ => new NpgsqlConnectionFactory(connectionString));

        services.AddDotrailsJwtAuthentication(configuration);
        services.AddDotrailsMassTransit<NetworkOpsDbContext>(
            configuration,
            consumerAssemblies: typeof(DependencyInjection).Assembly);

        return services;
    }
}
