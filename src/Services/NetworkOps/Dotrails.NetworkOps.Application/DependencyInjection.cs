using Dotrails.BuildingBlocks.Application;
using Microsoft.Extensions.DependencyInjection;

namespace Dotrails.NetworkOps.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddNetworkOpsApplication(this IServiceCollection services)
    {
        services.AddBuildingBlocksApplication(typeof(DependencyInjection).Assembly);
        return services;
    }
}
