using Dotrails.BuildingBlocks.Application;
using Microsoft.Extensions.DependencyInjection;

namespace Dotrails.Commercial.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddCommercialApplication(this IServiceCollection services)
    {
        services.AddBuildingBlocksApplication(typeof(DependencyInjection).Assembly);
        return services;
    }
}
