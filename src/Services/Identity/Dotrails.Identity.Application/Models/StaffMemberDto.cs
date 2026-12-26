namespace Dotrails.Identity.Application.Models;

public sealed record StaffMemberDto(
    Guid UserId,
    string Email,
    string FirstName,
    string LastName,
    string EmployeeNumber,
    string StaffRole,
    string EmploymentStatus,
    Guid? HomeHqId,
    Guid? HomeDepotId,
    DateTimeOffset CreatedAtUtc
);
