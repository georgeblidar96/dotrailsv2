using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.Identity.Domain.Enums;

namespace Dotrails.Identity.Application.Features.Staff.UpdateStaffRole;

public sealed record UpdateStaffRoleCommand(
    Guid TargetUserId,
    StaffRole? NewRole,
    EmploymentStatus? NewStatus
) : ICommand;

