using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.VerifyEmail;

public class VerifyEmailAppUserCommandValidator : AbstractValidator<VerifyEmailAppUserCommandRequest>
{
    public VerifyEmailAppUserCommandValidator()
    {
        
    }
}
