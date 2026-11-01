using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.PositionCommands.Update;

public sealed record UpdatePositionCommandRequest(
    Guid Id,
    string Name) : IRequest<IResult>;
