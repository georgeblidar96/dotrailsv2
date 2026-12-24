using Dotrails.BuildingBlocks.Infrastructure.Web;

namespace Dotrails.Identity.Api.Endpoints;

public sealed class PingEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/auth/ping", () => Results.Ok(new
        {
            Service = "dotrails.identity",
            Status = "healthy",
            TimestampUtc = DateTimeOffset.UtcNow
        }))
        .WithTags("System")
        .WithName("IdentityPing");
    }
}
