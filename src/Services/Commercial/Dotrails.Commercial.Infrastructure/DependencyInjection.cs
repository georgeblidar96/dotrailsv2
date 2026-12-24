using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.BuildingBlocks.Infrastructure.Auth;
using Dotrails.BuildingBlocks.Infrastructure.Messaging;
using Dotrails.BuildingBlocks.Infrastructure.Persistence;
using Dotrails.Commercial.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Dotrails.Commercial.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCommercialInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("dotrails-commercial")
            ?? "Host=localhost;Database=dotrails_commercial;Username=postgres;Password=postgres";

        services.AddDbContext<CommercialDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<CommercialDbContext>());
        services.AddSingleton<IDbConnectionFactory>(_ => new NpgsqlConnectionFactory(connectionString));

        services.AddDotrailsJwtAuthentication(configuration);
        services.AddDotrailsMassTransit<CommercialDbContext>(
            configuration,
            consumerAssemblies: typeof(DependencyInjection).Assembly);

        return services;
    }
}
