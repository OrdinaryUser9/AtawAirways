using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.ResetPassword;

public class ResetPasswordAppUserCommandValidation : AbstractValidator<ResetPasswordAppUserCommandRequest>
{
    public ResetPasswordAppUserCommandValidation()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.");

        // may delete it
        RuleFor(x => x.ResetToken)
            .NotEmpty().WithMessage("Token is required.");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters long.")
            .MaximumLength(50).WithMessage("Password must be less than 50 characters long.")
            .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches(@"[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches(@"[0-9]").WithMessage("Password must contain at least one digit.")
            .Matches(@"[_\@\$\!\%\*\?\$]").WithMessage("Password must contain at least one special character.");

        RuleFor(x => x.ConfirmNewPassword)
            .NotEmpty().WithMessage("Password is required.")
            .Equal(x => x.NewPassword).WithMessage("Password do not match.");
    }
}
