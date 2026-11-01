using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.DeactivateAccount;

public class DeactivateAccountAppUserCommandValidator : AbstractValidator<DeactivateAccountAppUserCommandRequest>
{
    public DeactivateAccountAppUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("ID is required.");
    }
}
