using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.BuildingBlocks.Infrastructure.Auth;
using Dotrails.BuildingBlocks.Infrastructure.Messaging;
using Dotrails.BuildingBlocks.Infrastructure.Persistence;
using Dotrails.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Dotrails.Identity.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("dotrails-identity")
            ?? "Host=localhost;Database=dotrails_identity;Username=postgres;Password=postgres";

        services.AddDbContext<IdentityDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<IdentityDbContext>());
        services.AddSingleton<IDbConnectionFactory>(_ => new NpgsqlConnectionFactory(connectionString));

        services.AddDotrailsJwtAuthentication(configuration);
        services.AddDotrailsMassTransit<IdentityDbContext>(
            configuration,
            consumerAssemblies: typeof(DependencyInjection).Assembly);

        return services;
    }
}
