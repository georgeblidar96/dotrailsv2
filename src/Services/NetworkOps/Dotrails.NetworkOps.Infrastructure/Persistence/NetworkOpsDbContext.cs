using Dotrails.BuildingBlocks.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dotrails.NetworkOps.Infrastructure.Persistence;

public sealed class NetworkOpsDbContext(
    DbContextOptions<NetworkOpsDbContext> options,
    IPublisher publisher)
    : BaseDbContext(options, publisher)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NetworkOpsDbContext).Assembly);
    }
}
