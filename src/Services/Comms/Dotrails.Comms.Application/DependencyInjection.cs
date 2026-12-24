using Dotrails.BuildingBlocks.Application;
using Microsoft.Extensions.DependencyInjection;

namespace Dotrails.Comms.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddCommsApplication(this IServiceCollection services)
    {
        services.AddBuildingBlocksApplication(typeof(DependencyInjection).Assembly);
        return services;
    }
}
