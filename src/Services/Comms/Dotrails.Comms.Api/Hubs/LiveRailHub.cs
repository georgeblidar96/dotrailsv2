using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;

namespace Dotrails.Comms.Api.Hubs;

public sealed class LiveRailHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "disruptions:global");

        var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? Context.User?.FindFirstValue("sub");

        if (!string.IsNullOrWhiteSpace(userId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"customer:{userId}");
        }

        await base.OnConnectedAsync();
    }

    public Task SubscribeToTrainRun(Guid trainRunId) =>
        Groups.AddToGroupAsync(Context.ConnectionId, $"trainrun:{trainRunId}");

    public Task UnsubscribeFromTrainRun(Guid trainRunId) =>
        Groups.RemoveFromGroupAsync(Context.ConnectionId, $"trainrun:{trainRunId}");
}
