using Dotrails.BuildingBlocks.Domain;

namespace Dotrails.Identity.Domain.Entities;

public sealed class AuditLog : AggregateRoot<Guid>
{
    private AuditLog()
    {
    }

    private AuditLog(
        Guid id,
        Guid actorUserId,
        string actorEmail,
        string serviceName,
        string action,
        string entityType,
        Guid entityId,
        string diffJson,
        string? ipAddress,
        DateTimeOffset createdAtUtc)
        : base(id)
    {
        ActorUserId = actorUserId;
        ActorEmail = actorEmail;
        ServiceName = serviceName;
        Action = action;
        EntityType = entityType;
        EntityId = entityId;
        DiffJson = diffJson;
        IpAddress = ipAddress;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid ActorUserId { get; private set; }
    public string ActorEmail { get; private set; } = string.Empty;
    public string ServiceName { get; private set; } = string.Empty;
    public string Action { get; private set; } = string.Empty;
    public string EntityType { get; private set; } = string.Empty;
    public Guid EntityId { get; private set; }
    public string DiffJson { get; private set; } = "{}";
    public string? IpAddress { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }

    public static AuditLog Create(
        Guid actorUserId,
        string actorEmail,
        string serviceName,
        string action,
        string entityType,
        Guid entityId,
        string diffJson,
        string? ipAddress = null)
    {
        if (actorUserId == Guid.Empty)
        {
            throw new DomainException("AuditLog.InvalidActorUserId", "Actor user ID cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(actorEmail))
        {
            throw new DomainException("AuditLog.InvalidActorEmail", "Actor email cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(serviceName))
        {
            throw new DomainException("AuditLog.InvalidServiceName", "Service name cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(action))
        {
            throw new DomainException("AuditLog.InvalidAction", "Action cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(entityType))
        {
            throw new DomainException("AuditLog.InvalidEntityType", "Entity type cannot be empty.");
        }

        if (entityId == Guid.Empty)
        {
            throw new DomainException("AuditLog.InvalidEntityId", "Entity ID cannot be empty.");
        }

        var normalizedDiff = string.IsNullOrWhiteSpace(diffJson) ? "{}" : diffJson.Trim();
        var normalizedIp = string.IsNullOrWhiteSpace(ipAddress) ? null : ipAddress.Trim();

        return new AuditLog(
            Guid.CreateVersion7(),
            actorUserId,
            actorEmail.Trim(),
            serviceName.Trim(),
            action.Trim().ToUpperInvariant(),
            entityType.Trim(),
            entityId,
            normalizedDiff,
            normalizedIp,
            DateTimeOffset.UtcNow);
    }
}