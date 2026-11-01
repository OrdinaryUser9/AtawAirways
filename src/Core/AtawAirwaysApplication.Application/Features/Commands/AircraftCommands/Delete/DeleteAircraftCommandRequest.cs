using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AircraftCommands.Delete;

public sealed record DeleteAircraftCommandRequest
    (Guid AircraftId) : IRequest<IResult>;
