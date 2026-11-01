using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.DeleteAccount;

public class DeleteAccountAppUserCommandValidator : AbstractValidator<DeleteAccountAppUserCommandRequest>
{
    public DeleteAccountAppUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("ID is required.");
    }
}
