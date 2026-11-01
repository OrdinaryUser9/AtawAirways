using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.UpdateProfile;

public class UpdateProfileAppUserCommandValidator : AbstractValidator<UpdateProfileAppUserCommandRequest>
{
    public UpdateProfileAppUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("ID is required.");

        RuleFor(x => x.FirstName)
            .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.");

        RuleFor(x => x.LastName)
            .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.");
    }
}
