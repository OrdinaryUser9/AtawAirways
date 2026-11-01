using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AirportCommands.Create;

public class CreateAirportCommandValidator : AbstractValidator<CreateAirportCommandRequest>
{
    public CreateAirportCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City is required.");

        RuleFor(x => x.CountryCode)
            .NotEmpty().WithMessage("Country code is required.")
            .Length(3).WithMessage("Country code should consist of 3 letters.");
    }
}
