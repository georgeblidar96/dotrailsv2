using Dapper;
using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.BuildingBlocks.Domain;
using Dotrails.Identity.Application.Abstractions;
using Dotrails.Identity.Application.Models;
using Dotrails.Identity.Domain.Errors;

namespace Dotrails.Identity.Application.Features.Auth.GetCurrentUser;

file sealed record UserRow(Guid Id, string Email, string FirstName, string LastName, string PreferredLanguage);

public sealed class GetCurrentUserQueryHandler(
    ICurrentUserService currentUserService,
    IDbConnectionFactory dbConnectionFactory
) : IQueryHandler<GetCurrentUserQuery, CurrentUserResponse>
{
    public async Task<Result<CurrentUserResponse>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId is null)
        {
            return IdentityErrors.UserNotFound;
        }

        using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        const string sql = """
        SELECT id AS Id,
           email AS Email,
           first_name AS FirstName,
           last_name AS LastName,
           preferred_language AS PreferredLanguage
        FROM asp_net_users
        WHERE id = @UserId;

        SELECT r.name
        FROM asp_net_user_roles ur
        INNER JOIN asp_net_roles r ON r.id = ur.role_id
        WHERE ur.user_id = @UserId;

        SELECT employee_number AS EmployeeNumber,
           staff_role AS StaffRole,
           employment_status AS EmploymentStatus,
           home_hq_id AS HomeHqId,
           home_depot_id AS HomeDepotId
        FROM staff_profiles
        WHERE user_id = @UserId;
        """;

        var command = new CommandDefinition(sql, new { UserId = userId.Value }, cancellationToken: cancellationToken);
        using var multi = await connection.QueryMultipleAsync(command);

        var user = await multi.ReadSingleOrDefaultAsync<UserRow>();
        if (user is null)
        {
            return IdentityErrors.UserNotFound;
        }

        var roles = (await multi.ReadAsync<string>()).ToList();
        var staff = await multi.ReadSingleOrDefaultAsync<StaffSummaryDto>();

        return new CurrentUserResponse(user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.PreferredLanguage,
            roles,
            staff
        );
    }
}