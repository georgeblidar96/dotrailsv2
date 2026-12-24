using Dotrails.BuildingBlocks.Infrastructure.Web;

namespace Dotrails.Comms.Api.Endpoints;

public sealed class PingEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/news/ping", () => Results.Ok(new
        {
            Service = "dotrails.comms",
            Status = "healthy",
            TimestampUtc = DateTimeOffset.UtcNow
        }))
        .WithTags("System")
        .WithName("CommsPing");
    }
}
