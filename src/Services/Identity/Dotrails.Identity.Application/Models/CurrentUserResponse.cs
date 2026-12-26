namespace Dotrails.Identity.Application.Models;

public sealed record CurrentUserResponse(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string PreferredLanguage,
    IReadOnlyList<string> Roles,
    StaffSummaryDto? Staff
);

public sealed record StaffSummaryDto(
    string EmployeeNumber,
    string StaffRole,
    string EmploymentStatus,
    Guid? HomeHqId,
    Guid? HomeDepotId
);
