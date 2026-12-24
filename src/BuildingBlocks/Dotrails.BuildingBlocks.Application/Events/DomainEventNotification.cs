using Dotrails.BuildingBlocks.Domain;
using MediatR;

namespace Dotrails.BuildingBlocks.Application.Events;

public sealed record DomainEventNotification<TDomainEvent>(TDomainEvent DomainEvent) : INotification
    where TDomainEvent : IDomainEvent;
