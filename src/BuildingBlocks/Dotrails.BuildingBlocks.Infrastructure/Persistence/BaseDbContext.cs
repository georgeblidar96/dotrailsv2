using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.BuildingBlocks.Application.Events;
using Dotrails.BuildingBlocks.Domain;
using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dotrails.BuildingBlocks.Infrastructure.Persistence;

public abstract class BaseDbContext(
    DbContextOptions options,
    IPublisher publisher)
    : DbContext(options), IUnitOfWork
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var domainEvents = ChangeTracker
            .Entries<IHasDomainEvents>()
            .Select(entry => entry.Entity)
            .SelectMany(entity =>
            {
                var events = entity.DomainEvents.ToList();
                entity.ClearDomainEvents();
                return events;
            })
            .ToList();

        foreach (var domainEvent in domainEvents)
        {
            var notificationType = typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType());
            if (Activator.CreateInstance(notificationType, domainEvent) is INotification notification)
            {
                await publisher.Publish(notification, cancellationToken);
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
