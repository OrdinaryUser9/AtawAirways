using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.FlightCommands.Delete;

public sealed record DeleteFlightCommandRequest(
    Guid Id) : IRequest<IResult>;
