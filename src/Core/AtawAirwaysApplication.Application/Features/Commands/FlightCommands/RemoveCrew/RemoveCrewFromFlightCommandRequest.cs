using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.FlightCommands.RemoveCrew;

public sealed record RemoveCrewFromFlightCommandRequest(
    Guid FlightId,
    Guid WorkerId) : IRequest<IResult>;
