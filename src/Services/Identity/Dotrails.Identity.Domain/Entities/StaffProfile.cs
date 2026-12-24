using Dotrails.BuildingBlocks.Domain;
using Dotrails.Identity.Domain.Enums;

namespace Dotrails.Identity.Domain.Entities;

public sealed class StaffProfile : AggregateRoot<Guid>
{
    private StaffProfile()
    {
    }

    private StaffProfile(
        Guid userId,
        string employeeNumber,
        StaffRole staffRole,
        EmploymentStatus employmentStatus,
        Guid? homeHqId,
        Guid? homeDepotId,
        DateTimeOffset createdAtUtc)
        : base(userId)
    {
        EmployeeNumber = employeeNumber;
        StaffRole = staffRole;
        EmploymentStatus = employmentStatus;
        HomeHqId = homeHqId;
        HomeDepotId = homeDepotId;
        CreatedAtUtc = createdAtUtc;
    }

    public string EmployeeNumber { get; private set; } = string.Empty;
    public StaffRole StaffRole { get; private set; }
    public Guid? HomeHqId { get; private set; }
    public Guid? HomeDepotId { get; private set; }
    public EmploymentStatus EmploymentStatus { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }

    public static StaffProfile Create(
        Guid userId,
        string employeeNumber,
        StaffRole staffRole,
        Guid? homeHqId = null,
        Guid? homeDepotId = null)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("StaffProfile.InvalidUserId", "User ID cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(employeeNumber))
        {
            throw new DomainException("StaffProfile.InvalidEmployeeNumber", "Employee number cannot be empty.");
        }

        if (!Enum.IsDefined(staffRole))
        {
            throw new DomainException("StaffProfile.InvalidRole", "Invalid staff role.");
        }

        if (homeHqId == Guid.Empty)
        {
            throw new DomainException("StaffProfile.InvalidHomeHqId", "Home HQ ID cannot be an empty GUID.");
        }

        if (homeDepotId == Guid.Empty)
        {
            throw new DomainException("StaffProfile.InvalidHomeDepotId", "Home depot ID cannot be an empty GUID.");
        }

        var normalizedEmployeeNumber = employeeNumber.Trim().ToUpperInvariant();

        return new StaffProfile(
            userId,
            normalizedEmployeeNumber,
            staffRole,
            EmploymentStatus.Active,
            homeHqId,
            homeDepotId,
            DateTimeOffset.UtcNow);
    }

    public void ChangeRole(StaffRole newRole)
    {
        if (!Enum.IsDefined(newRole))
        {
            throw new DomainException("StaffProfile.InvalidRole", "Invalid staff role.");
        }

        if (EmploymentStatus == EmploymentStatus.Terminated)
        {
            throw new DomainException("StaffProfile.Terminated", "Cannot change the role of a terminated staff member.");
        }

        StaffRole = newRole;
    }

    public void UpdateStatus(EmploymentStatus newStatus)
    {
        if (!Enum.IsDefined(newStatus))
        {
            throw new DomainException("StaffProfile.InvalidStatus", "Invalid employment status.");
        }

        EmploymentStatus = newStatus;
    }

    public void AssignLocations(Guid? homeHqId, Guid? homeDepotId)
    {
        if (homeHqId == Guid.Empty)
        {
            throw new DomainException("StaffProfile.InvalidHomeHqId", "Home HQ ID cannot be an empty GUID.");
        }

        if (homeDepotId == Guid.Empty)
        {
            throw new DomainException("StaffProfile.InvalidHomeDepotId", "Home depot ID cannot be an empty GUID.");
        }

        HomeHqId = homeHqId;
        HomeDepotId = homeDepotId;
    }
}