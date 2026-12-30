using Dapper;
using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.BuildingBlocks.Domain;
using Dotrails.Identity.Application.Models;

namespace Dotrails.Identity.Application.Features.AuditLogs.GetAuditLogs;

public sealed class GetAuditLogsQueryHandler(
    IDbConnectionFactory dbConnectionFactory
) : IQueryHandler<GetAuditLogsQuery, PagedResult<AuditLogDto>>
{
    public async Task<Result<PagedResult<AuditLogDto>>> Handle(GetAuditLogsQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var offset = (page - 1) * pageSize;

        var entityType = string.IsNullOrWhiteSpace(request.EntityType) ? null : request.EntityType.Trim();
        var action = string.IsNullOrWhiteSpace(request.Action) ? null : request.Action.Trim().ToUpperInvariant();
        var actorUserId = request.ActorUserId == Guid.Empty ? null : request.ActorUserId;

        const string sql = """
            SELECT COUNT(*)
            FROM audit_logs
            WHERE (CAST(@EntityType AS text) IS NULL OR entity_type = @EntityType)
            AND (CAST(@Action AS text) IS NULL OR action = @Action)
            AND (CAST(@ActorUserId AS uuid) IS NULL OR actor_user_id = @ActorUserId);

           SELECT id AS Id,
           actor_user_id AS ActorUserId,
           actor_email AS ActorEmail,
           service_name AS ServiceName,
           action AS Action,
           entity_type AS EntityType,
           entity_id AS EntityId,
           diff_json::text AS DiffJson,
           ip_address::text AS IpAddress,
           created_at_utc AS CreatedAtUtc
            FROM audit_logs
            WHERE (CAST(@EntityType AS text) IS NULL OR entity_type = @EntityType)
            AND (CAST(@Action AS text) IS NULL OR action = @Action)
            AND (CAST(@ActorUserId AS uuid) IS NULL OR actor_user_id = @ActorUserId)
            ORDER BY created_at_utc DESC
            LIMIT @PageSize OFFSET @Offset;
        """;

        using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var parameters = new
        {
            EntityType = entityType,
            Action = action,
            ActorUserId = actorUserId,
            PageSize = pageSize,
            Offset = offset
        };

        var command = new CommandDefinition(sql, parameters, cancellationToken: cancellationToken);

        using var multi = await connection.QueryMultipleAsync(command);

        var totalCount = await multi.ReadSingleAsync<long>();
        var items = (await multi.ReadAsync<AuditLogDto>()).ToList();

        return new PagedResult<AuditLogDto>(items, page, pageSize, totalCount);
    }
}