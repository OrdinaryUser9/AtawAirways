using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.FlightCommands.Create;

public sealed record CreateFlightCommandRequest(
    DateTime FlightTime,
    TimeSpan FlightDuration,
    Guid AircraftId,
    Guid FromAirportId,
    Guid ToAirportId) : IRequest<IResult>;
