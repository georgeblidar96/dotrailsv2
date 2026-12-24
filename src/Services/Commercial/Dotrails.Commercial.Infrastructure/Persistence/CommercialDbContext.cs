using Dotrails.BuildingBlocks.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dotrails.Commercial.Infrastructure.Persistence;

public sealed class CommercialDbContext(
    DbContextOptions<CommercialDbContext> options,
    IPublisher publisher)
    : BaseDbContext(options, publisher)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CommercialDbContext).Assembly);
    }
}
