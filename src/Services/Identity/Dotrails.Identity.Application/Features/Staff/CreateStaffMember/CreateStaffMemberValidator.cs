using FluentValidation;

namespace Dotrails.Identity.Application.Features.Staff.CreateStaffMember;

public sealed class CreateStaffMemberValidator : AbstractValidator<CreateStaffMemberCommand>
{
    public CreateStaffMemberValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(x => x.TemporaryPassword)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(128)
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit.");

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.EmployeeNumber)
            .NotEmpty()
            .MaximumLength(32);

        RuleFor(x => x.StaffRole)
            .IsInEnum();

        RuleFor(x => x.PreferredLanguage)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(8);
    }
}