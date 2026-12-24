using Dotrails.BuildingBlocks.Application;
using Microsoft.Extensions.DependencyInjection;

namespace Dotrails.Identity.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityApplication(this IServiceCollection services)
    {
        services.AddBuildingBlocksApplication(typeof(DependencyInjection).Assembly);
        return services;
    }
}
