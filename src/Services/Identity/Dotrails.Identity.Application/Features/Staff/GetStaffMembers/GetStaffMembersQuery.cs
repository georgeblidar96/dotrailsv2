using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.Identity.Application.Models;

namespace Dotrails.Identity.Application.Features.Staff.GetStaffMembers;

public sealed record GetStaffMembersQuery(
    int Page = 1,
    int PageSize = 20,
    string? Role = null,
    string? Status = null
) : IQuery<PagedResult<StaffMemberDto>>;