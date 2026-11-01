using AtawAirwaysApplication.Application.Abstractions.Repositories.AirportRepository;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AirportCommands.Delete;

public class DeleteAirportCommandValidator : AbstractValidator<DeleteAirportCommandRequest>
{
    public DeleteAirportCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Airport ID is required.");
    }
}