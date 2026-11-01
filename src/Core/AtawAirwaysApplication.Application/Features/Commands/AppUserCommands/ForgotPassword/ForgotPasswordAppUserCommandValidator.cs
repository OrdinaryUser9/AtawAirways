using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.ForgotPassword;

public class ForgotPasswordAppUserCommandValidator : AbstractValidator<ForgotPasswordAppUserCommandRequest>
{
    public ForgotPasswordAppUserCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email is not valid.");
    }
}
