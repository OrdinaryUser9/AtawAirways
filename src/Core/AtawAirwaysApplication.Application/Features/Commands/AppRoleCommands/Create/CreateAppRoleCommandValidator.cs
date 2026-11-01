using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppRoleCommands.Create;

public class CreateAppRoleCommandValidator : AbstractValidator<CreateAppRoleCommandRequest>
{
    public CreateAppRoleCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Role name is required.")
            .MaximumLength(50).WithMessage("Role name cannot exceed 50 characters.");
    }
}
