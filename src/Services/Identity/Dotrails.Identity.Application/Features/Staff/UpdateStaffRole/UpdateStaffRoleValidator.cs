using FluentValidation;

namespace Dotrails.Identity.Application.Features.Staff.UpdateStaffRole;

public sealed class UpdateStaffRoleValidator : AbstractValidator<UpdateStaffRoleCommand>
{
    public UpdateStaffRoleValidator()
    {
        RuleFor(x => x.TargetUserId)
            .NotEmpty();

        RuleFor(x => x)
            .Must(x => x.NewRole.HasValue || x.NewStatus.HasValue)
            .WithMessage("At least one of NewRole or NewStatus must be provided.");

        RuleFor(x => x.NewRole)
            .IsInEnum()
            .When(x => x.NewRole.HasValue);

        RuleFor(x => x.NewStatus)
            .IsInEnum()
            .When(x => x.NewStatus.HasValue);
    }
}
