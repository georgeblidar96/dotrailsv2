using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.Identity.Application.Models;
using Dotrails.Identity.Domain.Enums;

namespace Dotrails.Identity.Application.Features.Staff.CreateStaffMember;

public sealed record CreateStaffMemberCommand(
    string Email,
    string TemporaryPassword,
    string FirstName,
    string LastName,
    string EmployeeNumber,
    StaffRole StaffRole,
    Guid? HomeHqId = null,
    Guid? HomeDepotId = null,
    string PreferredLanguage = "en"
) : ICommand<StaffMemberDto>;