using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.ChangePassword;

public class ChangePasswordAppUserCommandValidator : AbstractValidator<ChangePasswordAppUserCommandRequest>
{
    public ChangePasswordAppUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("ID is required.");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters long.")
            .MaximumLength(50).WithMessage("Password must be less than 50 characters long.")
            .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches(@"[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches(@"[0-9]").WithMessage("Password must contain at least one digit.")
            .Matches(@"[_\@\$\!\%\*\?\$]").WithMessage("Password must contain at least one special character.")
            .NotEqual(x => x.CurrentPassword).WithMessage("New password cannot be the same as the current password.");
    }
}
