using Dotrails.BuildingBlocks.Infrastructure.Web;

namespace Dotrails.NetworkOps.Api.Endpoints;

public sealed class PingEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/network/ping", () => Results.Ok(new
        {
            Service = "dotrails.networkops",
            Status = "healthy",
            TimestampUtc = DateTimeOffset.UtcNow
        }))
        .WithTags("System")
        .WithName("NetworkOpsPing");
    }
}
