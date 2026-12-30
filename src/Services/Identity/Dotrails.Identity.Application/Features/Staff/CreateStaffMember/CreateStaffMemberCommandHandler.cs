using System.Text.Json;
using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.BuildingBlocks.Domain;
using Dotrails.Identity.Application.Abstractions;
using Dotrails.Identity.Application.Models;
using Dotrails.Identity.Domain.Entities;
using Dotrails.Identity.Domain.Enums;
using Dotrails.Identity.Domain.Errors;
using Dotrails.Identity.Domain.Repositories;

namespace Dotrails.Identity.Application.Features.Staff.CreateStaffMember;

public sealed class CreateStaffMemberCommandHandler(
    IStaffProfileRepository staffProfileRepository,
    IIdentityUserService identityUserService,
    IAuditLogRepository auditLogRepository,
    ICurrentUserService currentUserService,
    IUnitOfWork unitOfWork
) : ICommandHandler<CreateStaffMemberCommand, StaffMemberDto>
{
    public async Task<Result<StaffMemberDto>> Handle(
        CreateStaffMemberCommand request,
        CancellationToken cancellationToken)
    {
        if (currentUserService.UserId is null || string.IsNullOrWhiteSpace(currentUserService.Email))
        {
            return IdentityErrors.InvalidCredentials;
        }

        var employeeNumber = request.EmployeeNumber.Trim().ToUpperInvariant();

        var isEmployeeExisting = await staffProfileRepository.ExistsByEmployeeNumberAsync(
            employeeNumber,
            cancellationToken
        );

        if (isEmployeeExisting)
        {
            return IdentityErrors.DuplicateEmployeeNumber;
        }

        var newEmployeeResult = await identityUserService.CreateUserAsync(
            request.Email,
            request.TemporaryPassword,
            request.FirstName,
            request.LastName,
            request.PreferredLanguage,
            request.StaffRole.ToRoleName(),
            cancellationToken
        );

        if (newEmployeeResult.IsFailure)
        {
            return newEmployeeResult.Error;
        }

        var user = newEmployeeResult.Value;

        var profile = StaffProfile.Create(
            user.Id,
            employeeNumber,
            request.StaffRole,
            request.HomeHqId,
            request.HomeDepotId
        );

        staffProfileRepository.Add(profile);

        var diffJson = JsonSerializer.Serialize(new
        {
            user.Email,
            profile.EmployeeNumber,
            StaffRole = profile.StaffRole.ToRoleName(),
            EmploymentStatus = profile.EmploymentStatus.ToString().ToUpperInvariant(),
            profile.HomeHqId,
            profile.HomeDepotId
        });

        var auditLog = AuditLog.Create(
            currentUserService.UserId.Value,
            currentUserService.Email,
            "Identity",
            "CREATE",
            "StaffProfile",
            profile.Id,
            diffJson,
            currentUserService.IpAddress
        );

        auditLogRepository.Add(auditLog);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new StaffMemberDto(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            profile.EmployeeNumber,
            profile.StaffRole.ToRoleName(),
            profile.EmploymentStatus.ToString().ToUpperInvariant(),
            profile.HomeHqId,
            profile.HomeDepotId,
            profile.CreatedAtUtc
        );
    }
}