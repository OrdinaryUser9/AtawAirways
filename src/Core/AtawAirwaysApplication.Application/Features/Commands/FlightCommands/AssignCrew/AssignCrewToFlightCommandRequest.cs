using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.FlightCommands.AssignCrew;

public sealed record AssignCrewToFlightCommandRequest(
    Guid FlightId,
    Guid WorkerId,
    CrewPosition CrewPosition) : IRequest<IResult>;
