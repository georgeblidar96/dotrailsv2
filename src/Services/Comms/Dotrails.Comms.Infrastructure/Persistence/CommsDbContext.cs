using Dotrails.BuildingBlocks.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dotrails.Comms.Infrastructure.Persistence;

public sealed class CommsDbContext(
    DbContextOptions<CommsDbContext> options,
    IPublisher publisher)
    : BaseDbContext(options, publisher)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CommsDbContext).Assembly);
    }
}
