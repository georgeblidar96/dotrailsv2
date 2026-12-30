using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.Identity.Application.Models;

namespace Dotrails.Identity.Application.Features.AuditLogs.GetAuditLogs;

public sealed record GetAuditLogsQuery(
    int Page = 1,
    int PageSize = 25,
    string? EntityType = null,
    string? Action = null,
    Guid? ActorUserId = null
) : IQuery<PagedResult<AuditLogDto>>;