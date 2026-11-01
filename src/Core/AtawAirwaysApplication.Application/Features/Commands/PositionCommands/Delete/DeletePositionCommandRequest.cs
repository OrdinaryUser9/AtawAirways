using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.PositionCommands.Delete;

public sealed record DeletePositionCommandRequest(
    Guid Id) : IRequest<IResult>;
