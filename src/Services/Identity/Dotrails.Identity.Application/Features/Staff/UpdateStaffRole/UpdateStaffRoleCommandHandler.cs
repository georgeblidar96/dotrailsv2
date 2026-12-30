using System.Text.Json;
using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.BuildingBlocks.Domain;
using Dotrails.Identity.Application.Abstractions;
using Dotrails.Identity.Domain.Entities;
using Dotrails.Identity.Domain.Enums;
using Dotrails.Identity.Domain.Errors;
using Dotrails.Identity.Domain.Repositories;

namespace Dotrails.Identity.Application.Features.Staff.UpdateStaffRole;

public sealed class UpdateStaffRoleCommandHandler(
    ICurrentUserService currentUserService,
    IStaffProfileRepository staffProfileRepository,
    IIdentityUserService identityUserService,
    IAuditLogRepository auditLogRepository,
    IUnitOfWork unitOfWork
) : ICommandHandler<UpdateStaffRoleCommand>
{
    public async Task<Result> Handle(
        UpdateStaffRoleCommand request,
        CancellationToken cancellationToken)
    {
        if (currentUserService.UserId is null || string.IsNullOrWhiteSpace(currentUserService.Email))
        {
            return Result.Failure(IdentityErrors.InvalidCredentials);
        }

        if (request.NewRole.HasValue && request.TargetUserId == currentUserService.UserId)
        {
            return Result.Failure(IdentityErrors.CannotChangeOwnRole);
        }

        var profile = await staffProfileRepository.GetByIdAsync(request.TargetUserId, cancellationToken);
        if (profile is null)
        {
            return Result.Failure(IdentityErrors.StaffProfileNotFound);
        }

        var previousRole = profile.StaffRole;
        var previousStatus = profile.EmploymentStatus;

        if (request.NewStatus.HasValue)
        {
            profile.UpdateStatus(request.NewStatus.Value);
        }

        if (request.NewRole.HasValue)
        {
            profile.ChangeRole(request.NewRole.Value);

            var replaceRoleResult = await identityUserService.ReplaceRoleAsync(
                profile.Id,
                request.NewRole.Value.ToRoleName(),
                cancellationToken
            );

            if (replaceRoleResult.IsFailure)
            {
                return replaceRoleResult;
            }
        }

        var diffJson = JsonSerializer.Serialize(new
        {
            Before = new
            {
                StaffRole = previousRole.ToRoleName(),
                EmploymentStatus = previousStatus.ToString().ToUpperInvariant()
            },
            After = new
            {
                StaffRole = profile.StaffRole.ToRoleName(),
                EmploymentStatus = profile.EmploymentStatus.ToString().ToUpperInvariant()
            }
        });

        var auditLog = AuditLog.Create(
            currentUserService.UserId.Value,
            currentUserService.Email,
            "Identity",
            "UPDATE",
            "StaffProfile",
            profile.Id,
            diffJson,
            currentUserService.IpAddress
        );

        auditLogRepository.Add(auditLog);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}