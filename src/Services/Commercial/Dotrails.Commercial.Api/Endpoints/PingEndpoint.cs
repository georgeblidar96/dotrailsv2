using Dotrails.BuildingBlocks.Infrastructure.Web;

namespace Dotrails.Commercial.Api.Endpoints;

public sealed class PingEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/bookings/ping", () => Results.Ok(new
        {
            Service = "dotrails.commercial",
            Status = "healthy",
            TimestampUtc = DateTimeOffset.UtcNow
        }))
        .WithTags("System")
        .WithName("CommercialPing");
    }
}
