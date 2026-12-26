namespace Dotrails.Identity.Application.Models;

public sealed record AuditLogDto(
    Guid Id,
    Guid ActorUserId,
    string ActorEmail,
    string ServiceName,
    string Action,
    string EntityType,
    Guid EntityId,
    string DiffJson,
    string? IpAddress,
    DateTimeOffset CreatedAtUtc
);
