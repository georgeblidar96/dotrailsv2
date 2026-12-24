using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.BuildingBlocks.Infrastructure.Auth;
using Dotrails.BuildingBlocks.Infrastructure.Messaging;
using Dotrails.BuildingBlocks.Infrastructure.Persistence;
using Dotrails.Comms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Dotrails.Comms.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCommsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("dotrails-comms")
            ?? "Host=localhost;Database=dotrails_comms;Username=postgres;Password=postgres";

        services.AddDbContext<CommsDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<CommsDbContext>());
        services.AddSingleton<IDbConnectionFactory>(_ => new NpgsqlConnectionFactory(connectionString));

        services.AddDotrailsJwtAuthentication(configuration);
        services.AddDotrailsMassTransit<CommsDbContext>(
            configuration,
            consumerAssemblies: typeof(DependencyInjection).Assembly);

        var signalR = services.AddSignalR();
        var redisConnectionString = configuration.GetConnectionString("redis");
        if (!string.IsNullOrWhiteSpace(redisConnectionString))
        {
            signalR.AddStackExchangeRedis(redisConnectionString, options =>
            {
                options.Configuration.ChannelPrefix = StackExchange.Redis.RedisChannel.Literal("dotrails:signalr");
            });
        }

        return services;
    }
}
