using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.ChangeEmail;

public class ChangeEmailAppUserCommandValidator : AbstractValidator<ChangeEmailAppUserCommandRequest>
{
    public ChangeEmailAppUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("ID is required.");

        RuleFor(x => x.NewEmail)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("New email address is not valid");
    }
}
