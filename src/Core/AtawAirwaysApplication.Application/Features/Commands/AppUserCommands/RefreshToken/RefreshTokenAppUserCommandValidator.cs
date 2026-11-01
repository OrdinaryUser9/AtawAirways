using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.RefreshToken;

public class RefreshTokenAppUserCommandValidator : AbstractValidator<RefreshTokenAppUserCommandRequest>
{
    public RefreshTokenAppUserCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("Refresh token is required.");
        RuleFor(x => x.AccessToken)
            .NotEmpty().WithMessage("Access token is required.");
    }
}
