using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.Logout;

public class LogoutAppUserCommandValidator : AbstractValidator<LogoutAppUserCommandRequest>
{
    public LogoutAppUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("ID is required.");
    }
}
