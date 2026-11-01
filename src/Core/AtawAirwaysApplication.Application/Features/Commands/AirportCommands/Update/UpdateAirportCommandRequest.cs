using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AirportCommands.Update;

public sealed record UpdateAirportCommandRequest
    (Guid AirportId,
    string Name,
    string City,
    string CountryCode) : IRequest<IResult>;
