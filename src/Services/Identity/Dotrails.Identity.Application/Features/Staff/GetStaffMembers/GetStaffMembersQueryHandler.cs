using Dapper;
using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.BuildingBlocks.Domain;
using Dotrails.Identity.Application.Models;

namespace Dotrails.Identity.Application.Features.Staff.GetStaffMembers;

public sealed class GetStaffMembersQueryHandler(
    IDbConnectionFactory dbConnectionFactory
) : IQueryHandler<GetStaffMembersQuery, PagedResult<StaffMemberDto>>
{
    public async Task<Result<PagedResult<StaffMemberDto>>> Handle(
        GetStaffMembersQuery request,
        CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var offset = (page - 1) * pageSize;

        var role = string.IsNullOrWhiteSpace(request.Role) ? null : request.Role.Trim().ToUpperInvariant();
        var status = string.IsNullOrWhiteSpace(request.Status) ? null : request.Status.Trim().ToUpperInvariant();

        const string sql = """
            SELECT COUNT(*)
            FROM staff_profiles sp
            WHERE (CAST(@Role AS text) IS NULL OR sp.staff_role = @Role)
            AND (CAST(@Status AS text) IS NULL OR sp.employment_status = @Status);

            SELECT sp.user_id AS UserId,
            u.email AS Email,
            u.first_name AS FirstName,
            u.last_name AS LastName,
            sp.employee_number AS EmployeeNumber,
            sp.staff_role AS StaffRole,
            sp.employment_status AS EmploymentStatus,
            sp.home_hq_id AS HomeHqId,
            sp.home_depot_id AS HomeDepotId,
            sp.created_at_utc AS CreatedAtUtc
            FROM staff_profiles sp
            INNER JOIN asp_net_users u ON u.id = sp.user_id
            WHERE (CAST(@Role AS text) IS NULL OR sp.staff_role = @Role)
            AND (CAST(@Status AS text) IS NULL OR sp.employment_status = @Status)
            ORDER BY sp.created_at_utc DESC
            LIMIT @PageSize OFFSET @Offset;
        """;

        using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var parameters = new
        {
            Role = role,
            Status = status,
            PageSize = pageSize,
            Offset = offset
        };

        var command = new CommandDefinition(sql, parameters, cancellationToken: cancellationToken);

        using var multi = await connection.QueryMultipleAsync(command);

        var totalCount = await multi.ReadSingleAsync<long>();

        var items = (await multi.ReadAsync<StaffMemberDto>()).ToList();

        return new PagedResult<StaffMemberDto>(items, page, pageSize, totalCount);
    }
}