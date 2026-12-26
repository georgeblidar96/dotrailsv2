namespace Dotrails.Identity.Application.Abstractions;

public interface IIntegrationEventPublisher
{
    Task PublishAsync<TEvent>(
        TEvent message,
        CancellationToken cancellationToken = default
    ) where TEvent : class;
}