using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppRoleCommands.Delete;

public class DeleteAppRoleCommandValidator : AbstractValidator<DeleteAppRoleCommandRequest>
{
    public DeleteAppRoleCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Role ID is required.")
            .NotEqual(Guid.Empty).WithMessage("Role ID cannot be an empty GUID.");
    }
}
